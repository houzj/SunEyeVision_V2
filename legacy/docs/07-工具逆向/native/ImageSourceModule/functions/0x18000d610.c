// rea decompile_all
// name: CMyAlgorithmManager::MonitoringSubFolderDeInit
// address: 0x18000d610
// body: available
// range: 0x18000d610-0x18000d81a inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* public: int __cdecl CMyAlgorithmManager::MonitoringSubFolderDeInit(void) __ptr64 */

int __thiscall CMyAlgorithmManager::MonitoringSubFolderDeInit(CMyAlgorithmManager *this)

{
  char cVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  int iVar6;
  
                    /* 0xd610  28  ?MonitoringSubFolderDeInit@CMyAlgorithmManager@@QEAAHXZ */
  this[0x25c98] = (CMyAlgorithmManager)0x0;
  this[0x25cc4] = (CMyAlgorithmManager)0x1;
  if ((longlong)*(HANDLE *)(this + 0x25cf8) - 1U < 0xfffffffffffffffe) {
    PostQueuedCompletionStatus(*(HANDLE *)(this + 0x25cf8),0,0,(LPOVERLAPPED)0x0);
  }
  iVar6 = _Mtx_lock(this + 0x25d00);
  if (iVar6 != 0) {
    std::_Throw_C_error(iVar6);
  }
  puVar2 = *(undefined8 **)(this + 0x25d08);
  puVar3 = (undefined8 *)*puVar2;
  while (puVar3 != puVar2) {
    CancelIo(*(HANDLE *)(puVar3[8] + 0x10230));
    if (*(char *)((longlong)puVar3 + 0x19) == '\0') {
      puVar4 = (undefined8 *)puVar3[2];
      if (*(char *)((longlong)puVar4 + 0x19) == '\0') {
        cVar1 = *(char *)((longlong)*puVar4 + 0x19);
        puVar3 = puVar4;
        puVar4 = (undefined8 *)*puVar4;
        while (cVar1 == '\0') {
          cVar1 = *(char *)((longlong)*puVar4 + 0x19);
          puVar3 = puVar4;
          puVar4 = (undefined8 *)*puVar4;
        }
      }
      else {
        cVar1 = *(char *)((longlong)puVar3[1] + 0x19);
        puVar5 = (undefined8 *)puVar3[1];
        puVar4 = puVar3;
        while ((puVar3 = puVar5, cVar1 == '\0' && (puVar4 == (undefined8 *)puVar3[2]))) {
          cVar1 = *(char *)((longlong)puVar3[1] + 0x19);
          puVar5 = (undefined8 *)puVar3[1];
          puVar4 = puVar3;
        }
      }
    }
  }
  iVar6 = _Mtx_unlock(this + 0x25d00);
  if (iVar6 != 0) {
    std::_Throw_C_error(iVar6);
  }
  if (*(HANDLE *)(this + 0x25cf0) != (HANDLE)0x0) {
    WaitForSingleObject(*(HANDLE *)(this + 0x25cf0),4000);
    CloseHandle(*(HANDLE *)(this + 0x25cf0));
    *(undefined8 *)(this + 0x25cf0) = 0;
  }
  iVar6 = _Mtx_lock(this + 0x25d00);
  if (iVar6 != 0) {
    std::_Throw_C_error(iVar6);
  }
  puVar2 = *(undefined8 **)(this + 0x25d08);
  puVar3 = (undefined8 *)*puVar2;
  while (puVar3 != puVar2) {
    CloseHandle(*(HANDLE *)(puVar3[8] + 0x10230));
    operator_delete((void *)puVar3[8]);
    puVar3[8] = 0;
    if (*(char *)((longlong)puVar3 + 0x19) == '\0') {
      puVar4 = (undefined8 *)puVar3[2];
      if (*(char *)((longlong)puVar4 + 0x19) == '\0') {
        cVar1 = *(char *)((longlong)*puVar4 + 0x19);
        puVar3 = puVar4;
        puVar4 = (undefined8 *)*puVar4;
        while (cVar1 == '\0') {
          cVar1 = *(char *)((longlong)*puVar4 + 0x19);
          puVar3 = puVar4;
          puVar4 = (undefined8 *)*puVar4;
        }
      }
      else {
        cVar1 = *(char *)((longlong)puVar3[1] + 0x19);
        puVar5 = (undefined8 *)puVar3[1];
        puVar4 = puVar3;
        while ((puVar3 = puVar5, cVar1 == '\0' && (puVar4 == (undefined8 *)puVar3[2]))) {
          cVar1 = *(char *)((longlong)puVar3[1] + 0x19);
          puVar5 = (undefined8 *)puVar3[1];
          puVar4 = puVar3;
        }
      }
    }
  }
  iVar6 = _Mtx_unlock(this + 0x25d00);
  if (iVar6 != 0) {
    std::_Throw_C_error(iVar6);
  }
  if ((longlong)*(HANDLE *)(this + 0x25cf8) - 1U < 0xfffffffffffffffe) {
    CloseHandle(*(HANDLE *)(this + 0x25cf8));
    *(undefined8 *)(this + 0x25cf8) = 0xffffffffffffffff;
  }
  return 0;
}

