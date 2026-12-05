// rea decompile_all
// name: FUN_180003b70
// address: 0x180003b70
// body: available
// range: 0x180003b70-0x180003ee1 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


uint * FUN_180003b70(longlong *param_1,uint *param_2,uint *param_3)

{
  uint uVar1;
  uint uVar2;
  longlong lVar3;
  uint *puVar4;
  int iVar5;
  byte *pbVar6;
  uint *puVar7;
  longlong *plVar8;
  longlong lVar9;
  uint *_Str2;
  uint *_Str1;
  uint *puVar10;
  uint *puVar11;
  char *pcVar12;
  uint *local_68;
  undefined8 local_60;
  uint local_58 [2];
  void *local_50;
  void *pvStack_48;
  
  local_60 = 0xfffffffffffffffe;
  lVar3 = param_1[1];
  *(int *)(lVar3 + 0xa4) = *(int *)(lVar3 + 0xa4) + 1;
  if (*(int *)(lVar3 + 0xa4) == 100) {
    FUN_180005640(lVar3,0x12,*(undefined4 *)(lVar3 + 0xa0),"Element nesting is too deep.");
  }
  puVar11 = (uint *)0x0;
  puVar7 = puVar11;
  if ((*(int *)(param_1[1] + 0x6c) == 0) && (param_2 != (uint *)0x0)) {
    while (puVar7 = puVar11, (char)*param_2 != '\0') {
      local_68 = (uint *)0x0;
      pbVar6 = FUN_1800037a0(param_1[1],(byte *)param_2,&local_68);
      puVar4 = local_68;
      if (local_68 == (uint *)0x0) break;
      uVar1 = local_68[0xc];
      local_58[0] = 0;
      local_50 = (void *)0x0;
      pvStack_48 = (void *)0x0;
      puVar7 = (uint *)(**(code **)(*(longlong *)local_68 + 0x80))(local_68,pbVar6,local_58);
      if (puVar7 == (uint *)0x0) {
        FUN_180003ef0((longlong *)puVar4);
        if (*(int *)(param_1[1] + 0x6c) == 0) {
          FUN_180005640(param_1[1],0xf,uVar1,(char *)0x0);
        }
LAB_180003ea4:
        puVar7 = puVar11;
        if ((local_58[0] & 0x200) != 0) {
          operator_delete__(local_50);
          puVar7 = (uint *)0x0;
        }
        break;
      }
      plVar8 = (longlong *)(**(code **)(*(longlong *)puVar4 + 0x48))();
      if ((plVar8 != (longlong *)0x0) &&
         ((lVar9 = (**(code **)(*param_1 + 0x38))(param_1), lVar9 == 0 ||
          (((longlong *)param_1[7] != (longlong *)0x0 &&
           (((lVar9 = (**(code **)(*(longlong *)param_1[7] + 0x48))(), lVar9 == 0 ||
             ((longlong *)param_1[8] == (longlong *)0x0)) ||
            (lVar9 = (**(code **)(*(longlong *)param_1[8] + 0x48))(), lVar9 == 0)))))))) {
        lVar9 = (**(code **)(*plVar8 + 0x30))(plVar8);
        if (lVar9 == 0) {
          FUN_180003340((uint *)(plVar8 + 3));
        }
        pcVar12 = "XMLDeclaration value=%s";
        iVar5 = 0xb;
LAB_180003dbb:
        FUN_180005640(param_1[1],iVar5,uVar1,pcVar12);
        FUN_180003ef0((longlong *)puVar4);
        goto LAB_180003ea4;
      }
      puVar10 = puVar4;
      plVar8 = (longlong *)(**(code **)(*(longlong *)puVar4 + 8))();
      if (plVar8 != (longlong *)0x0) {
        uVar2 = *(uint *)(plVar8 + 0xd);
        puVar10 = (uint *)(ulonglong)uVar2;
        if (uVar2 != 2) {
          if (local_50 == pvStack_48) {
            if (uVar2 != 0) goto LAB_180003d2c;
          }
          else if (uVar2 == 0) {
            lVar9 = (**(code **)(*plVar8 + 0x30))(plVar8);
            _Str2 = puVar11;
            if (lVar9 == 0) {
              _Str2 = (uint *)FUN_180003340((uint *)(plVar8 + 3));
            }
            puVar10 = local_58;
            _Str1 = (uint *)FUN_180003340(puVar10);
            if ((_Str1 == _Str2) ||
               (iVar5 = strncmp((char *)_Str1,(char *)_Str2,0x7fffffff), puVar10 = _Str1, iVar5 == 0
               )) goto LAB_180003d2c;
          }
          lVar9 = (**(code **)(*plVar8 + 0x30))(plVar8);
          if (lVar9 == 0) {
            FUN_180003340((uint *)(plVar8 + 3));
          }
          pcVar12 = "XMLElement name=%s";
          iVar5 = 0xe;
          goto LAB_180003dbb;
        }
        if ((param_3 != (uint *)0x0) && (puVar11 = (uint *)(plVar8 + 3), puVar11 != param_3)) {
          if ((*param_3 & 0x200) != 0) {
            operator_delete__(*(void **)(param_3 + 2));
          }
          *param_3 = 0;
          param_3[2] = 0;
          param_3[3] = 0;
          param_3[4] = 0;
          param_3[5] = 0;
          *param_3 = *puVar11;
          *(longlong *)(param_3 + 2) = plVar8[4];
          *(longlong *)(param_3 + 4) = plVar8[5];
          *puVar11 = 0;
          plVar8[4] = 0;
          plVar8[5] = 0;
        }
        (**(code **)(**(longlong **)(puVar4 + 0x18) + 0x20))();
        FUN_180003ef0((longlong *)puVar4);
        if ((local_58[0] & 0x200) != 0) {
          operator_delete__(local_50);
        }
        break;
      }
LAB_180003d2c:
      if (*(longlong *)(puVar4 + 2) == param_1[1]) {
        FUN_180003f90(puVar10,(longlong)puVar4);
        if (param_1[8] == 0) {
          param_1[8] = (longlong)puVar4;
          param_1[7] = (longlong)puVar4;
          puVar4[0x12] = 0;
          puVar4[0x13] = 0;
        }
        else {
          *(uint **)(param_1[8] + 0x50) = puVar4;
          *(longlong *)(puVar4 + 0x12) = param_1[8];
          param_1[8] = (longlong)puVar4;
        }
        puVar4[0x14] = 0;
        puVar4[0x15] = 0;
        *(longlong **)(puVar4 + 4) = param_1;
      }
      param_2 = puVar7;
      if ((local_58[0] & 0x200) != 0) {
        operator_delete__(local_50);
      }
    }
  }
  *(int *)(lVar3 + 0xa4) = *(int *)(lVar3 + 0xa4) + -1;
  return puVar7;
}

