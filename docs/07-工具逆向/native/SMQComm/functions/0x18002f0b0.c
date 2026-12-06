// rea decompile_all
// name: FUN_18002f0b0
// address: 0x18002f0b0
// body: available
// range: 0x18002f0b0-0x18002f1fb inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_18002f0b0(longlong param_1)

{
  LPCRITICAL_SECTION lpCriticalSection;
  undefined8 *puVar1;
  undefined8 *puVar2;
  longlong *plVar3;
  undefined4 uVar4;
  char cVar5;
  undefined8 uVar6;
  longlong *plVar7;
  undefined1 auVar8 [16];
  undefined8 uVar9;
  undefined8 uVar10;
  
  if (*(int *)(param_1 + 0x7c) == 5) {
    lpCriticalSection = (LPCRITICAL_SECTION)(param_1 + 0x30);
    if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
      EnterCriticalSection(lpCriticalSection);
    }
    if (*(longlong *)(param_1 + 0x60) != 0) {
      puVar1 = *(undefined8 **)(param_1 + 0x58);
      for (puVar2 = (undefined8 *)*puVar1; puVar2 != puVar1; puVar2 = (undefined8 *)*puVar2) {
        auVar8 = *(undefined1 (*) [16])(puVar2 + 4);
        uVar4 = auVar8._12_4_;
        uVar9 = puVar2[2];
        uVar10 = puVar2[3];
        uVar6 = FUN_180005ca0();
        FUN_18002d0b0(uVar6,auVar8._0_8_,uVar4);
        cVar5 = FUN_180002bf0(3);
        if (cVar5 != '\0') {
          uVar6 = FUN_180002910();
          FUN_180002af0(uVar6,3,"[%s@%d] ClearRecvedData: recv data is last,mode:%d",
                        "CMQCommBase::ClearRecvedData",0x203,*(undefined4 *)(param_1 + 0x7c),auVar8,
                        uVar9,uVar10);
        }
      }
      plVar3 = *(longlong **)(param_1 + 0x58);
      plVar7 = (longlong *)*plVar3;
      *plVar3 = (longlong)plVar3;
      *(longlong *)(*(longlong *)(param_1 + 0x58) + 8) = *(longlong *)(param_1 + 0x58);
      *(undefined8 *)(param_1 + 0x60) = 0;
      if (plVar7 != *(longlong **)(param_1 + 0x58)) {
        do {
          plVar3 = (longlong *)*plVar7;
          operator_delete(plVar7);
          plVar7 = plVar3;
        } while (plVar3 != (longlong *)*(longlong *)(param_1 + 0x58));
      }
    }
    if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
      LeaveCriticalSection(lpCriticalSection);
    }
  }
  return;
}

