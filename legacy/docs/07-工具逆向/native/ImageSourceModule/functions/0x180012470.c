// rea decompile_all
// name: CMyAlgorithmManager::DeInit
// address: 0x180012470
// body: available
// range: 0x180012470-0x180012764 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* public: virtual int __cdecl CMyAlgorithmManager::DeInit(void) __ptr64 */

int __thiscall CMyAlgorithmManager::DeInit(CMyAlgorithmManager *this)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  longlong *plVar3;
  longlong *plVar4;
  ulonglong uVar5;
  uint uVar6;
  ulonglong uVar7;
  
                    /* 0x12470  17  ?DeInit@CMyAlgorithmManager@@UEAAHXZ */
  this[0x25d34] = (CMyAlgorithmManager)0x1;
  if (*(HANDLE *)(this + 0x25d38) != (HANDLE)0x0) {
    SetEvent(*(HANDLE *)(this + 0x25d38));
  }
  if (*(HANDLE *)(this + 0x25d48) != (HANDLE)0x0) {
    SetEvent(*(HANDLE *)(this + 0x25d48));
  }
  uVar5 = 0;
  if (*(HANDLE *)(this + 0x25d20) != (HANDLE)0x0) {
    WaitForSingleObject(*(HANDLE *)(this + 0x25d20),2000);
    CloseHandle(*(HANDLE *)(this + 0x25d20));
    *(undefined8 *)(this + 0x25d20) = 0;
  }
  if (*(void **)(this + 0x25d28) != (void *)0x0) {
    free(*(void **)(this + 0x25d28));
    *(undefined8 *)(this + 0x25d28) = 0;
  }
  *(undefined4 *)(this + 0x25d30) = 0;
  if (*(HANDLE *)(this + 0x25d38) != (HANDLE)0x0) {
    CloseHandle(*(HANDLE *)(this + 0x25d38));
    *(undefined8 *)(this + 0x25d38) = 0;
  }
  if (*(HANDLE *)(this + 0x25d48) != (HANDLE)0x0) {
    CloseHandle(*(HANDLE *)(this + 0x25d48));
    *(undefined8 *)(this + 0x25d48) = 0;
  }
  uVar7 = uVar5;
  if ((*(longlong *)(this + 0x25d58) - *(longlong *)(this + 0x25d50)) / 0x3a0 != 0) {
    do {
      if (*(longlong *)(*(longlong *)(this + 0x25d50) + 0x328 + uVar5) != 0) {
        (**(code **)(*(longlong *)(this + 0x10) + 0x10))
                  (this + 0x10,*(undefined4 *)(this + 0x24938),
                   *(undefined8 *)(*(longlong *)(this + 0x25d50) + 0x338 + uVar5));
        *(undefined8 *)(uVar5 + 0x328 + *(longlong *)(this + 0x25d50)) = 0;
      }
      if (*(longlong *)(*(longlong *)(this + 0x25d50) + 0x368 + uVar5) != 0) {
        (**(code **)(*(longlong *)(this + 0x10) + 0x10))
                  (this + 0x10,*(undefined4 *)(this + 0x24938),
                   *(undefined8 *)(*(longlong *)(this + 0x25d50) + 0x378 + uVar5));
        *(undefined8 *)(uVar5 + 0x368 + *(longlong *)(this + 0x25d50)) = 0;
      }
      uVar6 = (int)uVar7 + 1;
      uVar5 = uVar5 + 0x3a0;
      uVar7 = (ulonglong)uVar6;
    } while ((ulonglong)(longlong)(int)uVar6 <
             (ulonglong)((*(longlong *)(this + 0x25d58) - *(longlong *)(this + 0x25d50)) / 0x3a0));
  }
  if (*(longlong *)(this + 0x25aa8) != 0) {
    DestroyImageInstance();
    *(undefined8 *)(this + 0x25aa8) = 0;
  }
  if (*(longlong *)(this + 0x25ab0) != 0) {
    DestroyImageInstance();
    *(undefined8 *)(this + 0x25ab0) = 0;
  }
  if (*(longlong *)(this + 0x25ab8) != 0) {
    DestroyImageInstance();
    *(undefined8 *)(this + 0x25ab8) = 0;
  }
  if (*(longlong *)(this + 0x25ac0) != 0) {
    DestroyImageInstance();
    *(undefined8 *)(this + 0x25ac0) = 0;
  }
  if (*(void **)(this + 0x25ac8) != (void *)0x0) {
    operator_delete__(*(void **)(this + 0x25ac8));
    *(undefined8 *)(this + 0x25ac8) = 0;
  }
  if (*(void **)(this + 0x25ad8) != (void *)0x0) {
    operator_delete__(*(void **)(this + 0x25ad8));
    *(undefined8 *)(this + 0x25ad8) = 0;
    *(undefined4 *)(this + 0x25ae0) = 0;
  }
  if (*(void **)(this + 0x25ae8) != (void *)0x0) {
    operator_delete__(*(void **)(this + 0x25ae8));
    *(undefined8 *)(this + 0x25ae8) = 0;
    *(undefined4 *)(this + 0x25af0) = 0;
  }
  puVar1 = *(undefined8 **)(this + 0x25c88);
  for (puVar2 = (undefined8 *)*puVar1; puVar2 != puVar1; puVar2 = (undefined8 *)*puVar2) {
    if (puVar2[6] != 0) {
      VM_M_SetBinayData(*(undefined4 *)(puVar2 + 2),"FreeBuf",puVar2 + 3,0x40);
    }
  }
  plVar3 = *(longlong **)(this + 0x25c88);
  plVar4 = (longlong *)*plVar3;
  *plVar3 = (longlong)plVar3;
  *(longlong *)(*(longlong *)(this + 0x25c88) + 8) = *(longlong *)(this + 0x25c88);
  *(undefined8 *)(this + 0x25c90) = 0;
  if (plVar4 != *(longlong **)(this + 0x25c88)) {
    do {
      plVar3 = (longlong *)*plVar4;
      operator_delete(plVar4);
      plVar4 = plVar3;
    } while (plVar3 != (longlong *)*(longlong *)(this + 0x25c88));
  }
  return 0;
}

