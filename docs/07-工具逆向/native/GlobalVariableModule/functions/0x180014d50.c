// rea decompile_all
// name: FUN_180014d50
// address: 0x180014d50
// body: available
// range: 0x180014d50-0x1800150f8 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


DWORD FUN_180014d50(longlong param_1,char *param_2,longlong param_3,longlong *param_4)

{
  byte bVar1;
  bool bVar2;
  char cVar3;
  uint uVar4;
  DWORD DVar5;
  longlong *plVar6;
  undefined8 *puVar7;
  longlong lVar8;
  byte *pbVar9;
  shared_ptr<class___ExceptionPtr> *psVar10;
  _String_val<std::_Simple_types<char>_> *p_Var11;
  undefined8 uVar12;
  undefined4 local_res18;
  DWORD local_68;
  shared_ptr<__ExceptionPtr> local_60 [16];
  int local_50 [2];
  longlong local_48;
  DWORD local_40;
  DWORD local_3c;
  DWORD local_38;
  longlong *local_30;
  undefined8 *local_28;
  undefined8 local_20;
  undefined8 local_18;
  undefined8 local_10;
  
  local_10 = 0xfffffffffffffffe;
  local_50[0] = -1;
  local_68 = FUN_180015b10(param_1,param_2);
  if (local_68 == 0) {
    local_28 = (undefined8 *)FUN_180015ee0((longlong *)(param_1 + 0x70),local_50);
    FUN_180016400((undefined8 *)local_60);
    FUN_1800160b0(local_28,&local_48);
    while( true ) {
      plVar6 = FUN_180006d70(local_28,&local_18);
      bVar2 = FUN_180016070(&local_48,plVar6);
      if (!bVar2) break;
      puVar7 = (undefined8 *)FUN_180016370(&local_48);
      lVar8 = FUN_180009510(puVar7);
      pbVar9 = (byte *)(lVar8 + 0x14);
      lVar8 = (longlong)param_2 - (longlong)pbVar9;
      do {
        bVar1 = *pbVar9;
        if (bVar1 != pbVar9[lVar8]) {
          uVar4 = -(uint)(bVar1 < pbVar9[lVar8]) | 1;
          goto LAB_180014e76;
        }
        pbVar9 = pbVar9 + 1;
      } while (bVar1 != 0);
      uVar4 = 0;
LAB_180014e76:
      if (uVar4 == 0) {
        psVar10 = (shared_ptr<class___ExceptionPtr> *)FUN_180016370(&local_48);
        std::shared_ptr<__ExceptionPtr>::operator=(local_60,psVar10);
        break;
      }
      FUN_1800163b0(&local_48,&local_20);
    }
    bVar2 = FUN_1800186e0((undefined8 *)local_60);
    if (bVar2) {
      local_40 = 0xe0000007;
      FUN_180016480((longlong)local_60);
      local_68 = local_40;
    }
    else {
      lVar8 = FUN_180009510((undefined8 *)local_60);
      if ((ulonglong)*(uint *)(lVar8 + 0x10) < param_3 + 0x80U) {
        puVar7 = (undefined8 *)FUN_180009510((undefined8 *)local_60);
        DVar5 = FUN_180015800(param_1,0xffffffff,puVar7);
        if (DVar5 != 0) {
          cVar3 = HSlog_ShouldLog(4);
          if (cVar3 != '\0') {
            p_Var11 = (_String_val<std::_Simple_types<char>_> *)_Immortalize<>();
            uVar12 = FUN_180003ec0(p_Var11);
            HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] Close mapping %s fail",uVar12,0xffffffff,
                           "CModuleSharedMemoryBase::ReuseSharedMemory",0xc2,param_2);
          }
          local_3c = DVar5;
          FUN_180016480((longlong)local_60);
          return local_3c;
        }
        lVar8 = FUN_180009510((undefined8 *)local_60);
        local_res18 = (undefined4)param_3;
        *(undefined4 *)(lVar8 + 0x10) = local_res18;
        plVar6 = (longlong *)FUN_180009510((undefined8 *)local_60);
        uVar12 = FUN_1800153c0(param_1,0xffffffff,plVar6);
        local_68 = (DWORD)uVar12;
        if (local_68 != 0) {
          cVar3 = HSlog_ShouldLog(4);
          if (cVar3 != '\0') {
            p_Var11 = (_String_val<std::_Simple_types<char>_> *)_Immortalize<>();
            uVar12 = FUN_180003ec0(p_Var11);
            HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] Create mapping %s fail",uVar12,0xffffffff,
                           "CModuleSharedMemoryBase::ReuseSharedMemory",0xca,param_2);
          }
          local_38 = local_68;
          FUN_180016480((longlong)local_60);
          return local_38;
        }
      }
      local_30 = (longlong *)FUN_180009510((undefined8 *)local_60);
      local_30 = (longlong *)*local_30;
      *local_30 = param_3;
      *(undefined4 *)(local_30 + 10) = 0;
      plVar6 = (longlong *)FUN_180009510((undefined8 *)local_60);
      *param_4 = *plVar6 + 0x80;
      FUN_180016480((longlong)local_60);
    }
  }
  else {
    cVar3 = HSlog_ShouldLog(4);
    if (cVar3 != '\0') {
      p_Var11 = (_String_val<std::_Simple_types<char>_> *)_Immortalize<>();
      uVar12 = FUN_180003ec0(p_Var11);
      HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] Parse shared name %s fail",uVar12,0xffffffff,
                     "CModuleSharedMemoryBase::ReuseSharedMemory",0xd7,param_2);
    }
  }
  return local_68;
}

