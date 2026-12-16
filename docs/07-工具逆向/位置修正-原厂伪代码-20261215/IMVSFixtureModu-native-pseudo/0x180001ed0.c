// rea decompile_all
// name: FUN_180001ed0
// address: 0x180001ed0
// body: available
// range: 0x180001ed0-0x180002247 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB IMVSFixtureModu.pdb (GUID 0055d3ea-4489-4db4-a921-2bd583f9f9cb, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong * FUN_180001ed0(longlong *param_1,ulonglong *param_2,uint *param_3,undefined8 param_4)

{
  uint uVar1;
  ulonglong *puVar2;
  int iVar3;
  byte *pbVar4;
  ulonglong *puVar5;
  longlong *plVar6;
  longlong lVar7;
  ulonglong *_Str2;
  ulonglong *_Str1;
  ulonglong *puVar8;
  ulonglong *puVar9;
  ulonglong *puVar10;
  char *pcVar11;
  uint *puVar12;
  uint uVar13;
  undefined1 auStack_b8 [32];
  ulonglong *local_98;
  ulonglong *local_88;
  undefined8 local_80;
  undefined8 local_78;
  ulonglong local_70;
  void *local_68;
  void *pvStack_60;
  longlong local_58;
  ulonglong local_50;
  
  local_78 = 0xfffffffffffffffe;
  local_50 = DAT_180013000 ^ (ulonglong)auStack_b8;
  local_58 = param_1[1];
  *(int *)(local_58 + 0xa4) = *(int *)(local_58 + 0xa4) + 1;
  local_80 = param_4;
  if (*(int *)(local_58 + 0xa4) == 100) {
    FUN_1800038b0(local_58,0x12,*(undefined4 *)(local_58 + 0xa0),"Element nesting is too deep.");
  }
  puVar8 = (ulonglong *)0x0;
  puVar10 = (ulonglong *)0x0;
  puVar5 = puVar8;
  if ((*(int *)(param_1[1] + 0x6c) == 0) && (param_2 != (ulonglong *)0x0)) {
    while (puVar5 = puVar8, (char)*param_2 != '\0') {
      local_88 = (ulonglong *)0x0;
      pbVar4 = FUN_180001b00(param_1[1],(byte *)param_2,&local_88);
      puVar2 = local_88;
      puVar5 = puVar10;
      if (local_88 == (ulonglong *)0x0) break;
      uVar13 = (uint)local_88[6];
      local_88 = (ulonglong *)CONCAT44(local_88._4_4_,uVar13);
      local_70 = 0;
      local_68 = (void *)0x0;
      pvStack_60 = (void *)0x0;
      puVar5 = (ulonglong *)(**(code **)(*puVar2 + 0x80))(puVar2,pbVar4,&local_70);
      if (puVar5 == (ulonglong *)0x0) {
        FUN_180002250((longlong *)puVar2);
        if (*(int *)(param_1[1] + 0x6c) == 0) {
          FUN_1800038b0(param_1[1],0xf,uVar13,(char *)0x0);
        }
LAB_18000220a:
        puVar5 = puVar10;
        if ((local_70 & 0x200) != 0) {
          operator_delete__(local_68);
        }
        break;
      }
      plVar6 = (longlong *)(**(code **)(*puVar2 + 0x48))();
      if ((plVar6 != (longlong *)0x0) &&
         ((lVar7 = (**(code **)(*param_1 + 0x38))(param_1), lVar7 == 0 ||
          (((longlong *)param_1[7] != (longlong *)0x0 &&
           (((lVar7 = (**(code **)(*(longlong *)param_1[7] + 0x48))(), lVar7 == 0 ||
             ((longlong *)param_1[8] == (longlong *)0x0)) ||
            (lVar7 = (**(code **)(*(longlong *)param_1[8] + 0x48))(), lVar7 == 0)))))))) {
        lVar7 = (**(code **)(*plVar6 + 0x30))(plVar6);
        if (lVar7 == 0) {
          puVar8 = (ulonglong *)FUN_1800016d0((uint *)(plVar6 + 3));
        }
        pcVar11 = "XMLDeclaration value=%s";
        iVar3 = 0xb;
LAB_180002124:
        local_98 = puVar8;
        FUN_1800038b0(param_1[1],iVar3,uVar13,pcVar11);
        FUN_180002250((longlong *)puVar2);
        goto LAB_18000220a;
      }
      puVar9 = puVar2;
      plVar6 = (longlong *)(**(code **)(*puVar2 + 8))();
      if (plVar6 != (longlong *)0x0) {
        uVar1 = *(uint *)(plVar6 + 0xd);
        puVar9 = (ulonglong *)(ulonglong)uVar1;
        if (uVar1 != 2) {
          if (local_68 == pvStack_60) {
            if (uVar1 != 0) goto LAB_18000209b;
          }
          else if (uVar1 == 0) {
            lVar7 = (**(code **)(*plVar6 + 0x30))(plVar6);
            _Str2 = puVar8;
            if (lVar7 == 0) {
              _Str2 = (ulonglong *)FUN_1800016d0((uint *)(plVar6 + 3));
            }
            puVar9 = &local_70;
            _Str1 = (ulonglong *)FUN_1800016d0((uint *)puVar9);
            if ((_Str1 == _Str2) ||
               (iVar3 = strncmp((char *)_Str1,(char *)_Str2,0x7fffffff), puVar9 = _Str1, iVar3 == 0)
               ) goto LAB_18000209b;
            uVar13 = (uint)local_88;
          }
          lVar7 = (**(code **)(*plVar6 + 0x30))(plVar6);
          if (lVar7 == 0) {
            puVar8 = (ulonglong *)FUN_1800016d0((uint *)(plVar6 + 3));
          }
          pcVar11 = "XMLElement name=%s";
          iVar3 = 0xe;
          goto LAB_180002124;
        }
        if ((param_3 != (uint *)0x0) && (puVar12 = (uint *)(plVar6 + 3), puVar12 != param_3)) {
          if ((*param_3 & 0x200) != 0) {
            operator_delete__(*(void **)(param_3 + 2));
          }
          *param_3 = 0;
          param_3[2] = 0;
          param_3[3] = 0;
          param_3[4] = 0;
          param_3[5] = 0;
          *param_3 = *puVar12;
          *(longlong *)(param_3 + 2) = plVar6[4];
          *(longlong *)(param_3 + 4) = plVar6[5];
          *puVar12 = 0;
          plVar6[4] = 0;
          plVar6[5] = 0;
        }
        (**(code **)(*(longlong *)puVar2[0xc] + 0x20))();
        FUN_180002250((longlong *)puVar2);
        if ((local_70 & 0x200) != 0) {
          operator_delete__(local_68);
        }
        break;
      }
LAB_18000209b:
      if (puVar2[1] == param_1[1]) {
        FUN_1800022f0(puVar9,(longlong)puVar2);
        if (param_1[8] == 0) {
          param_1[8] = (longlong)puVar2;
          param_1[7] = (longlong)puVar2;
          puVar2[9] = 0;
        }
        else {
          *(ulonglong **)(param_1[8] + 0x50) = puVar2;
          puVar2[9] = param_1[8];
          param_1[8] = (longlong)puVar2;
        }
        puVar2[10] = 0;
        puVar2[2] = (ulonglong)param_1;
      }
      param_2 = puVar5;
      if ((local_70 & 0x200) != 0) {
        operator_delete__(local_68);
      }
    }
  }
  *(int *)(local_58 + 0xa4) = *(int *)(local_58 + 0xa4) + -1;
  return puVar5;
}

