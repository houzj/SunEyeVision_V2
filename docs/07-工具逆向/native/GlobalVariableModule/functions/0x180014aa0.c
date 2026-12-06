// rea decompile_all
// name: FUN_180014aa0
// address: 0x180014aa0
// body: available
// range: 0x180014aa0-0x180014d48 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


int FUN_180014aa0(longlong param_1,int param_2,char *param_3)

{
  byte bVar1;
  char cVar2;
  bool bVar3;
  uint uVar4;
  _String_val<std::_Simple_types<char>_> *p_Var5;
  undefined8 uVar6;
  undefined8 *puVar7;
  undefined8 *puVar8;
  longlong lVar9;
  byte *pbVar10;
  shared_ptr<class___ExceptionPtr> *psVar11;
  longlong *plVar12;
  longlong local_68;
  int local_60;
  int local_5c;
  int local_58;
  shared_ptr<__ExceptionPtr> local_50 [16];
  longlong local_40;
  undefined8 local_38;
  undefined8 local_30;
  undefined8 local_28;
  undefined8 local_20;
  undefined8 local_18;
  
  local_18 = 0xfffffffffffffffe;
  if (param_3 == (char *)0x0) {
    local_60 = -0x1fffffff;
  }
  else {
    local_60 = FUN_180015b10(param_1,param_3);
    if (local_60 == 0) {
      if (param_2 == local_58) {
        FUN_180016400((undefined8 *)local_50);
        local_30 = 0;
        puVar7 = (undefined8 *)FUN_180015ee0((longlong *)(param_1 + 0x70),&local_5c);
        puVar8 = (undefined8 *)FUN_180016120(puVar7);
        lVar9 = FUN_180009510(puVar8);
        pbVar10 = (byte *)(lVar9 + 0x14);
        lVar9 = (longlong)param_3 - (longlong)pbVar10;
        do {
          bVar1 = *pbVar10;
          if (bVar1 != pbVar10[lVar9]) {
            uVar4 = -(uint)(bVar1 < pbVar10[lVar9]) | 1;
            goto LAB_180014bf8;
          }
          pbVar10 = pbVar10 + 1;
        } while (bVar1 != 0);
        uVar4 = 0;
LAB_180014bf8:
        if (uVar4 == 0) {
          psVar11 = (shared_ptr<class___ExceptionPtr> *)FUN_180016120(puVar7);
          std::shared_ptr<__ExceptionPtr>::operator=(local_50,psVar11);
          FUN_180016210(puVar7);
        }
        else {
          FUN_1800160b0(puVar7,&local_68);
          while( true ) {
            plVar12 = FUN_180006d70(puVar7,&local_38);
            bVar3 = FUN_180016070(&local_68,plVar12);
            if (!bVar3) break;
            puVar8 = (undefined8 *)FUN_180016370(&local_68);
            lVar9 = FUN_180009510(puVar8);
            pbVar10 = (byte *)(lVar9 + 0x14);
            lVar9 = (longlong)param_3 - (longlong)pbVar10;
            do {
              bVar1 = *pbVar10;
              if (bVar1 != pbVar10[lVar9]) {
                uVar4 = -(uint)(bVar1 < pbVar10[lVar9]) | 1;
                goto LAB_180014ca7;
              }
              pbVar10 = pbVar10 + 1;
            } while (bVar1 != 0);
            uVar4 = 0;
LAB_180014ca7:
            if (uVar4 == 0) {
              psVar11 = (shared_ptr<class___ExceptionPtr> *)FUN_180016370(&local_68);
              std::shared_ptr<__ExceptionPtr>::operator=(local_50,psVar11);
              local_40 = local_68;
              FUN_180016260((longlong)puVar7,&local_28,local_68);
              break;
            }
            FUN_1800163b0(&local_68,&local_20);
          }
        }
        bVar3 = FUN_1800186a0((undefined8 *)local_50);
        if (bVar3) {
          puVar8 = (undefined8 *)FUN_180009510((undefined8 *)local_50);
          FUN_180015800(param_1,0xffffffff,puVar8);
          FUN_180016150(puVar7,local_50);
        }
        local_60 = 0;
        FUN_180016480((longlong)local_50);
      }
      else {
        cVar2 = HSlog_ShouldLog(4);
        if (cVar2 != '\0') {
          p_Var5 = (_String_val<std::_Simple_types<char>_> *)_Immortalize<>();
          uVar6 = FUN_180003ec0(p_Var5);
          HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] Module[%d] want release sharedmemory[%s]",uVar6
                         ,param_2,"CModuleSharedMemoryBase::ReleaseSharedMemory",0x80,param_2,
                         param_3);
        }
        local_60 = -0x1fffffff;
      }
    }
  }
  return local_60;
}

