// rea decompile_all
// name: FUN_18002f3d0
// address: 0x18002f3d0
// body: available
// range: 0x18002f3d0-0x18002f56a inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_18002f3d0(longlong param_1)

{
  LPCRITICAL_SECTION lpCriticalSection;
  longlong lVar1;
  longlong *plVar2;
  undefined8 uVar3;
  undefined4 uVar4;
  undefined4 uVar5;
  undefined8 uVar6;
  longlong lVar7;
  char cVar8;
  undefined8 uVar9;
  undefined2 local_28;
  
  lpCriticalSection = (LPCRITICAL_SECTION)(param_1 + 0x30);
  if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
    EnterCriticalSection(lpCriticalSection);
  }
  if (*(ulonglong *)(param_1 + 0x60) < 1000) {
    if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
                    /* WARNING: Could not recover jumptable at 0x00018002f40e. Too many branches */
                    /* WARNING: Treating indirect jump as call */
      LeaveCriticalSection(lpCriticalSection);
      return;
    }
  }
  else {
    lVar1 = **(longlong **)(param_1 + 0x58);
    uVar6 = *(undefined8 *)(lVar1 + 0x10);
    lVar7 = *(longlong *)(lVar1 + 0x20);
    uVar4 = *(undefined4 *)(lVar1 + 0x28);
    uVar5 = *(undefined4 *)(lVar1 + 0x2c);
    uVar9 = *(undefined8 *)(lVar1 + 0x30);
    plVar2 = (longlong *)**(undefined8 **)(param_1 + 0x58);
    *(longlong *)plVar2[1] = *plVar2;
    *(longlong *)(*plVar2 + 8) = plVar2[1];
    *(longlong *)(param_1 + 0x60) = *(longlong *)(param_1 + 0x60) + -1;
    operator_delete(plVar2);
    cVar8 = FUN_180002bf0(1);
    if (cVar8 != '\0') {
      uVar3 = *(undefined8 *)(param_1 + 0x60);
      local_28 = (undefined2)uVar9;
      uVar9 = FUN_180002910();
      FUN_180002af0(uVar9,1,
                    "[%s@%d] current m_listData size is[%d],buffer size[%d],data len[%d],pBuf[%p],seqNo[%d],hSocketHandle[%d]"
                    ,"CMQCommBase::CheckMaxCacheRecvData",0x24d,uVar3,uVar5,uVar4,lVar7,local_28,
                    uVar6);
    }
    if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
      LeaveCriticalSection(lpCriticalSection);
    }
    if (lVar7 == 0) {
      cVar8 = FUN_180002bf0(4);
      if (cVar8 != '\0') {
        uVar9 = FUN_180002910();
        FUN_180002af0(uVar9,4,"[%s@%d] XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX",
                      "CMQCommBase::CheckMaxCacheRecvData",599);
      }
    }
    else {
      uVar9 = FUN_180005ca0();
      FUN_18002d0b0(uVar9,lVar7,uVar5);
    }
  }
  return;
}

