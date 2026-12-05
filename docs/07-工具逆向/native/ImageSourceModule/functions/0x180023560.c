// rea decompile_all
// name: CMyAlgorithmManager::NotifyEvent
// address: 0x180023560
// body: available
// range: 0x180023560-0x180023689 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* public: int __cdecl CMyAlgorithmManager::NotifyEvent(int,void * __ptr64) __ptr64 */

int __thiscall CMyAlgorithmManager::NotifyEvent(CMyAlgorithmManager *this,int param_1,void *param_2)

{
  char cVar1;
  undefined8 *puVar2;
  undefined8 ***pppuVar3;
  undefined1 auStack_78 [32];
  char *local_58;
  undefined4 local_50;
  undefined4 local_48;
  undefined4 local_40;
  undefined8 local_38;
  undefined8 **local_30 [2];
  undefined4 local_20;
  ulonglong local_18;
  ulonglong local_10;
  
                    /* 0x23560  30  ?NotifyEvent@CMyAlgorithmManager@@QEAAHHPEAX@Z */
  local_38 = 0xfffffffffffffffe;
  local_10 = DAT_18003c000 ^ (ulonglong)auStack_78;
  if (param_1 == 1) {
    cVar1 = HSlog_ShouldLog(4);
    if (cVar1 != '\0') {
      if ((DAT_18003cf00 & 1) == 0) {
        DAT_18003cf00 = DAT_18003cf00 | 1;
        FUN_180001360();
        atexit(FUN_18002cbc0);
      }
      puVar2 = &DAT_18003cee0;
      if (0xf < DAT_18003cef8) {
        puVar2 = DAT_18003cee0;
      }
      local_40 = *(undefined4 *)(this + 0x259a8);
      local_48 = *(undefined4 *)(this + 0x259ac);
      local_50 = 0x17dc;
      local_58 = "CMyAlgorithmManager::NotifyEvent";
      HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] Load Sol end, CameraId %d, ImageType %d.",puVar2,
                     *(undefined4 *)(this + 0x24938));
    }
    if ((-1 < *(int *)(this + 0x259ac)) && (*(int *)(this + 0x259a8) == 2)) {
      FUN_18000c940((ulonglong *)local_30);
      pppuVar3 = local_30;
      if (0xf < local_18) {
        pppuVar3 = (undefined8 ***)local_30[0];
      }
      VM_M_SetBinayData(*(undefined4 *)(this + 0x259ac),"AddRelateProc",pppuVar3,local_20);
      if (0xf < local_18) {
        operator_delete(local_30[0]);
      }
    }
  }
  return -0x1fffff01;
}

