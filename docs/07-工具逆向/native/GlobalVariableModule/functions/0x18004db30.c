// rea decompile_all
// name: FUN_18004db30
// address: 0x18004db30
// body: available
// range: 0x18004db30-0x18004dc72 inclusive
// range: 0x18004dc78-0x18004dda2 inclusive
// range: 0x18004dda8-0x18004de8f inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined4 FUN_18004db30(longlong param_1,byte *param_2,char *param_3,int param_4)

{
  byte bVar1;
  char cVar2;
  undefined4 uVar3;
  uint uVar4;
  byte *pbVar5;
  undefined8 uVar6;
  longlong lVar7;
  _String_val<std::_Simple_types<char>_> *p_Var8;
  undefined1 *puVar9;
  char *pcVar10;
  
  pbVar5 = param_2;
  do {
    bVar1 = *pbVar5;
    if (bVar1 != pbVar5[(longlong)"DynamicInData" - (longlong)param_2]) {
      uVar4 = -(uint)(bVar1 < pbVar5[(longlong)"DynamicInData" - (longlong)param_2]) | 1;
      goto LAB_18004db7f;
    }
    pbVar5 = pbVar5 + 1;
  } while (bVar1 != 0);
  uVar4 = 0;
LAB_18004db7f:
  if (uVar4 == 0) {
    if (*(longlong *)(param_1 + 0x10) != 0) {
      operator_delete__(*(void **)(param_1 + 0x10));
      *(undefined8 *)(param_1 + 0x10) = 0;
    }
    if (*(longlong *)(param_1 + 0x10) == 0) {
      uVar6 = thunk_FUN_1800502e4((longlong)param_4);
      *(undefined8 *)(param_1 + 0x10) = uVar6;
      if (*(longlong *)(param_1 + 0x10) == 0) {
        return 0xe0000002;
      }
    }
    puVar9 = *(undefined1 **)(param_1 + 0x10);
    for (lVar7 = (longlong)param_4; lVar7 != 0; lVar7 = lVar7 + -1) {
      *puVar9 = 0;
      puVar9 = puVar9 + 1;
    }
    pcVar10 = *(char **)(param_1 + 0x10);
    for (lVar7 = (longlong)param_4; lVar7 != 0; lVar7 = lVar7 + -1) {
      *pcVar10 = *param_3;
      param_3 = param_3 + 1;
      pcVar10 = pcVar10 + 1;
    }
    *(int *)(param_1 + 0x18) = param_4;
    uVar3 = 0;
  }
  else {
    pbVar5 = param_2;
    do {
      bVar1 = *pbVar5;
      if (bVar1 != pbVar5[(longlong)"DynamicOutData" - (longlong)param_2]) {
        uVar4 = -(uint)(bVar1 < pbVar5[(longlong)"DynamicOutData" - (longlong)param_2]) | 1;
        goto LAB_18004dca2;
      }
      pbVar5 = pbVar5 + 1;
    } while (bVar1 != 0);
    uVar4 = 0;
LAB_18004dca2:
    if (uVar4 == 0) {
      if (*(longlong *)(param_1 + 0x20) != 0) {
        operator_delete__(*(void **)(param_1 + 0x20));
        *(undefined8 *)(param_1 + 0x20) = 0;
      }
      if (*(longlong *)(param_1 + 0x20) == 0) {
        uVar6 = thunk_FUN_1800502e4((longlong)param_4);
        *(undefined8 *)(param_1 + 0x20) = uVar6;
        if (*(longlong *)(param_1 + 0x20) == 0) {
          return 0xe0000002;
        }
      }
      puVar9 = *(undefined1 **)(param_1 + 0x20);
      for (lVar7 = (longlong)param_4; lVar7 != 0; lVar7 = lVar7 + -1) {
        *puVar9 = 0;
        puVar9 = puVar9 + 1;
      }
      pcVar10 = *(char **)(param_1 + 0x20);
      for (lVar7 = (longlong)param_4; lVar7 != 0; lVar7 = lVar7 + -1) {
        *pcVar10 = *param_3;
        param_3 = param_3 + 1;
        pcVar10 = pcVar10 + 1;
      }
      *(int *)(param_1 + 0x28) = param_4;
      FUN_18004e590(param_1);
      uVar3 = 0;
    }
    else {
      lVar7 = (longlong)"LogLevel" - (longlong)param_2;
      do {
        bVar1 = *param_2;
        if (bVar1 != param_2[lVar7]) {
          uVar4 = -(uint)(bVar1 < param_2[lVar7]) | 1;
          goto LAB_18004ddd2;
        }
        param_2 = param_2 + 1;
      } while (bVar1 != 0);
      uVar4 = 0;
LAB_18004ddd2:
      if (uVar4 == 0) {
        cVar2 = HSlog_ShouldLog(4);
        if (cVar2 != '\0') {
          uVar3 = HSlog_GetCurrentLevel();
          p_Var8 = (_String_val<std::_Simple_types<char>_> *)_Immortalize<>();
          uVar6 = FUN_180003ec0(p_Var8);
          HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] log level from %d change to %s",uVar6,
                         *(undefined4 *)(param_1 + 0x48),"CVmLogicModuleBase::SetParam",0xb7,uVar3,
                         param_3);
        }
        sscanf(param_3,"%d");
        HSlog_ResetLevel(0);
        uVar3 = 0;
      }
      else {
        uVar3 = 0xe000030d;
      }
    }
  }
  return uVar3;
}

