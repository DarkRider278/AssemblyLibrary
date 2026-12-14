using System.Collections;

namespace BaseCommunication.Drivers.VDCP
{
    /// <summary>
    /// Summary description for VdcpIdList.
    /// </summary>
    internal sealed class VdcpIdList
    {
        private readonly Hashtable _idTable = new Hashtable();
        private readonly object _idTableSyncRoot = new object();

        internal VdcpIdList()
        {}

        #region Private Methods

        private bool ExistId(string idName)
        {
            return _idTable.ContainsKey(idName.ToUpper());
        }

        private void DoAddId(string idName)
        {
            if (!ExistId(idName))
            {
                _idTable.Add(idName.ToUpper(), idName);
            }
        }

        private void DoDeleteId(string idName)
        {
            if (ExistId(idName))
            {
                _idTable.Remove(idName.ToUpper());
            }
        }

        #endregion

        internal void AddId(string idName)
        {
            lock (_idTableSyncRoot)
            {
                DoAddId(idName);
            }
        }

        internal void DeleteId(string idName)
        {
            lock (_idTableSyncRoot)
            {
                DoDeleteId(idName);
            }
        }

        internal void AddIdRange(string[] idNames)
        {
            lock (_idTableSyncRoot)
            {
                foreach (string idName in idNames)
                {
                    DoAddId(idName);
                }
            }
        }

        internal void DeleteIdRange(string[] idNames)
        {
            lock (_idTableSyncRoot)
            {
                foreach (string idName in idNames)
                {
                    DoDeleteId(idName);
                }
            }
        }

        internal int Count
        {
            get
            {
                lock (_idTableSyncRoot)
                {
                    return _idTable.Count;
                }
            }
        }

        internal string[] GetIds()
        {
            lock (_idTableSyncRoot)
            {
                ArrayList result = new ArrayList(_idTable.Count);
                foreach (DictionaryEntry entry in _idTable)
                {
                    result.Add(entry.Value);
                }
                result.Sort();
                return (string[]) result.ToArray(typeof (string));
            }
        }

        internal void Clear()
        {
            lock (_idTableSyncRoot)
            {
                _idTable.Clear();
            }
        }

        internal string[] GetNamesFromList(bool useLongNames, int maxTotalNamesLenght)
        {
            int totalNamesLenght = 0;
            ArrayList result = new ArrayList();
            string[] ids = GetIds();
            foreach (string id in ids)
            {
                totalNamesLenght += useLongNames ? id.Length : VDCPConstants.ID_LENGTH;
                if (totalNamesLenght > maxTotalNamesLenght && result.Count > 0)
                {
                    break;
                }
                result.Add(id);
                DeleteId(id);
            }
            return (string[]) result.ToArray(typeof (string));
        }
    }
}