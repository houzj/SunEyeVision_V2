// rea decompile_all
// name: FUN_18003b650
// address: 0x18003b650
// body: available
// range: 0x18003b650-0x18003b789 inclusive
// range: 0x18003b78b-0x18003b81f inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x18003b784 to EXTERNAL:0x49 MSVCP120.DLL::std::_Xbad_alloc (external=true, thunk=false, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Ghidra Listing reports a terminal call at 0x18003b81f with no resolved callee; its no-return basis is unknown.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_18003b650(void)

{
  ulonglong uVar1;
  size_t sVar2;
  code *pcVar3;
  undefined8 *_Dst;
  void *pvVar4;
  undefined8 *puVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  undefined8 *puVar8;
  longlong lVar9;
  
  uVar6 = 1;
  if (DAT_18005f430 != 0) {
    uVar6 = DAT_18005f430;
  }
  for (; (uVar6 == DAT_18005f430 || (uVar6 < 8)); uVar6 = uVar6 * 2) {
    if (0xfffffffffffffff - uVar6 < uVar6) {
      std::_Xlength_error("deque<T> too long");
      pcVar3 = (code *)swi(3);
      (*pcVar3)();
      return;
    }
  }
  uVar6 = uVar6 - DAT_18005f430;
  uVar1 = DAT_18005f430 + uVar6;
  _Dst = (undefined8 *)0x0;
  uVar7 = DAT_18005f438 >> 1;
  if ((uVar1 != 0) &&
     ((0x1fffffffffffffff < uVar1 || (_Dst = operator_new(uVar1 * 8), _Dst == (undefined8 *)0x0))))
  {
                    /* WARNING: Subroutine does not return */
    std::_Xbad_alloc();
  }
  sVar2 = ((longlong)
           ((DAT_18005f430 * 8 - (longlong)(DAT_18005f428 + uVar7)) + (longlong)DAT_18005f428) >> 3)
          * 8;
  pvVar4 = memmove(_Dst + uVar7,DAT_18005f428 + uVar7,sVar2);
  pvVar4 = (void *)((longlong)pvVar4 + sVar2);
  if (uVar6 < uVar7) {
    memmove(pvVar4,DAT_18005f428,uVar6 * 8);
    sVar2 = ((longlong)((uVar7 * 8 - (longlong)(DAT_18005f428 + uVar6)) + (longlong)DAT_18005f428)
            >> 3) * 8;
    pvVar4 = memmove(_Dst,DAT_18005f428 + uVar6,sVar2);
    uVar7 = uVar6;
    puVar8 = (undefined8 *)((longlong)pvVar4 + sVar2);
  }
  else {
    sVar2 = ((longlong)(uVar7 * 8) >> 3) * 8;
    pvVar4 = memmove(pvVar4,DAT_18005f428,sVar2);
    puVar5 = (undefined8 *)((longlong)pvVar4 + sVar2);
    lVar9 = uVar6 - uVar7;
    puVar8 = _Dst;
    if (lVar9 != 0) {
      for (; lVar9 != 0; lVar9 = lVar9 + -1) {
        *puVar5 = 0;
        puVar5 = puVar5 + 1;
      }
    }
  }
  if (uVar7 != 0) {
    for (; uVar7 != 0; uVar7 = uVar7 - 1) {
      *puVar8 = 0;
      puVar8 = puVar8 + 1;
    }
  }
  if (DAT_18005f428 != (undefined8 *)0x0) {
    operator_delete(DAT_18005f428);
  }
  DAT_18005f430 = DAT_18005f430 + uVar6;
  DAT_18005f428 = _Dst;
  return;
}

