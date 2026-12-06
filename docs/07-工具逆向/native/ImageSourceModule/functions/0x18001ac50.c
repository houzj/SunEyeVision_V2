// rea decompile_all
// name: CMyAlgorithmManager::SharedMemory2Data
// address: 0x18001ac50
// body: available
// range: 0x18001ac50-0x18001aec5 inclusive
// range: 0x18001aec7-0x18001aeda inclusive
// range: 0x18001aee2-0x18001aef6 inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x18001aec1 to 0x180029aa4 MSVCR120.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* public: int __cdecl CMyAlgorithmManager::SharedMemory2Data(int,int,class
   std::basic_string<char,struct std::char_traits<char>,class std::allocator<char> > const &
   __ptr64,unsigned char * __ptr64,int) __ptr64 */

int __thiscall
CMyAlgorithmManager::SharedMemory2Data
          (CMyAlgorithmManager *this,int param_1,int param_2,
          basic_string<char,std::char_traits<char>,std::allocator<char>_> *param_3,uchar *param_4,
          int param_5)

{
  char cVar1;
  DWORD DVar2;
  BOOL BVar3;
  int iVar4;
  HANDLE hFileMappingObject;
  int *piVar5;
  undefined8 *puVar6;
  int local_48 [2];
  int *local_40;
  HANDLE local_38;
  undefined8 local_30;
  
                    /* 0x1ac50  42
                       ?SharedMemory2Data@CMyAlgorithmManager@@QEAAHHHAEBV?$basic_string@DU?$char_traits@D@std@@V?$allocator@D@2@@std@@PEAEH@Z
                        */
  local_30 = 0xfffffffffffffffe;
  if (0xf < *(ulonglong *)(param_3 + 0x18)) {
    param_3 = *(basic_string<char,std::char_traits<char>,std::allocator<char>_> **)param_3;
  }
  hFileMappingObject = OpenFileMappingA(0xf001f,0,(LPCSTR)param_3);
  local_38 = hFileMappingObject;
  if (hFileMappingObject == (HANDLE)0x0) {
    cVar1 = HSlog_ShouldLog(4);
    if (cVar1 != '\0') {
      if ((DAT_18003cf00 & 1) == 0) {
        DAT_18003cf00 = DAT_18003cf00 | 1;
        FUN_180001360();
        atexit(FUN_18002cbc0);
      }
      puVar6 = &DAT_18003cee0;
      if (0xf < DAT_18003cef8) {
        puVar6 = DAT_18003cee0;
      }
      DVar2 = GetLastError();
      HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] SharedMemory2Data fail, OpenFileMapping error[%d]",
                     puVar6,*(undefined4 *)(this + 0x24938),"CMyAlgorithmManager::SharedMemory2Data"
                     ,0x1035,DVar2);
    }
  }
  else {
    piVar5 = MapViewOfFile(hFileMappingObject,0xf001f,0,0,0);
    local_40 = piVar5;
    if (piVar5 != (int *)0x0) {
      iVar4 = *piVar5;
      if (*(void **)(this + 0x25a38) != (void *)0x0) {
        operator_delete__(*(void **)(this + 0x25a38));
        *(undefined8 *)(this + 0x25a38) = 0;
      }
      iVar4 = ConvertDataImage(this,param_1,param_2,param_5,(uchar *)(piVar5 + 4),iVar4);
      if (iVar4 == 0) {
        FUN_180001920(piVar5);
        FUN_180001960(hFileMappingObject);
        return 0;
      }
      cVar1 = HSlog_ShouldLog(4);
      if (cVar1 != '\0') {
        puVar6 = FUN_180001320();
        if (0xf < (ulonglong)puVar6[3]) {
          puVar6 = (undefined8 *)*puVar6;
        }
        HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] ConvertDataImage return [%x]",puVar6,
                       *(undefined4 *)(this + 0x24938),"CMyAlgorithmManager::SharedMemory2Data",
                       0x1059,iVar4);
      }
      local_48[0] = iVar4;
                    /* WARNING: Subroutine does not return */
      _CxxThrowException(local_48,(ThrowInfo *)&DAT_180038fb8);
    }
    cVar1 = HSlog_ShouldLog(4);
    if (cVar1 != '\0') {
      if ((DAT_18003cf00 & 1) == 0) {
        DAT_18003cf00 = DAT_18003cf00 | 1;
        FUN_180001360();
        atexit(FUN_18002cbc0);
      }
      puVar6 = &DAT_18003cee0;
      if (0xf < DAT_18003cef8) {
        puVar6 = DAT_18003cee0;
      }
      DVar2 = GetLastError();
      HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] SharedMemory2Data fail, MapViewOfFile error[%d]",
                     puVar6,*(undefined4 *)(this + 0x24938),"CMyAlgorithmManager::SharedMemory2Data"
                     ,0x103d,DVar2);
    }
    BVar3 = CloseHandle(hFileMappingObject);
    if (BVar3 == 0) {
      GetLastError();
      return -0x1ffffffe;
    }
  }
  return -0x1ffffffe;
}

