
void FUN_18015a360(undefined8 *param_1,byte *param_2)

{
  ulonglong *puVar1;
  ulonglong uVar2;
  byte bVar3;
  longlong *plVar4;
  undefined8 **ppuVar5;
  undefined8 *puVar6;
  undefined8 uVar7;
  code *pcVar8;
  void *pvVar9;
  int iVar10;
  undefined8 **ppuVar11;
  byte *pbVar12;
  undefined8 *puVar13;
  undefined8 *puVar14;
  longlong *plVar15;
  undefined8 *puVar16;
  undefined4 uVar17;
  byte *pbVar18;
  undefined8 *local_res8;
  undefined8 *local_res10;
  undefined8 *local_res18;
  undefined8 *local_res20;
  void *local_78;
  undefined8 local_70;
  undefined8 local_68;
  undefined4 uStack_60;
  undefined4 uStack_5c;
  undefined4 local_58;
  undefined4 uStack_54;
  undefined4 uStack_50;
  undefined4 uStack_4c;
  
  local_70 = 0xfffffffffffffffe;
  pbVar18 = param_2;
  if (0xf < *(ulonglong *)(param_2 + 0x18)) {
    pbVar18 = *(byte **)param_2;
  }
  pbVar18 = pbVar18 + *(longlong *)(param_2 + 0x10);
  puVar14 = (undefined8 *)0x0;
  local_res18 = (undefined8 *)0x0;
  puVar1 = param_1 + 0xf;
  plVar4 = (longlong *)param_1[0x10];
  local_res8 = param_1;
  for (plVar15 = (longlong *)*puVar1; plVar15 != plVar4; plVar15 = plVar15 + 1) {
    puVar13 = (undefined8 *)*plVar15;
    if (puVar13 != (undefined8 *)0x0) {
      (**(code **)*puVar13)(puVar13,1);
    }
  }
  param_1[0x10] = *puVar1;
  if (0xf < *(ulonglong *)(param_2 + 0x18)) {
    param_2 = *(byte **)param_2;
  }
  puVar13 = param_1;
  if (param_2 != pbVar18) {
    do {
      if (*param_2 == 0x25) {
        if (puVar14 != (undefined8 *)0x0) {
          local_res18 = (undefined8 *)0x0;
          ppuVar11 = (undefined8 **)param_1[0x10];
          puVar16 = puVar14;
          local_res10 = puVar14;
          if ((&local_res10 < ppuVar11) &&
             (ppuVar5 = (undefined8 **)*puVar1, ppuVar5 <= &local_res10)) {
            if (ppuVar11 == (undefined8 **)param_1[0x11]) {
              FUN_18015a230(puVar1);
            }
            puVar14 = (undefined8 *)
                      (*puVar1 + ((longlong)&local_res10 - (longlong)ppuVar5 >> 3) * 8);
            puVar6 = (undefined8 *)param_1[0x10];
            if (puVar6 != (undefined8 *)0x0) {
              uVar7 = *puVar14;
              *puVar14 = 0;
              *puVar6 = uVar7;
              puVar16 = local_res10;
            }
          }
          else {
            if (ppuVar11 == (undefined8 **)param_1[0x11]) {
              FUN_18015a230(puVar1);
            }
            if ((undefined8 *)param_1[0x10] != (undefined8 *)0x0) {
              puVar16 = (undefined8 *)0x0;
              *(undefined8 *)param_1[0x10] = puVar14;
            }
          }
          param_1[0x10] = param_1[0x10] + 8;
          puVar14 = (undefined8 *)0x0;
          if (puVar16 != (undefined8 *)0x0) {
            (**(code **)*puVar16)(puVar16,1);
          }
        }
        pbVar12 = param_2 + 1;
        local_res20 = (undefined8 *)0x80;
        if (pbVar12 == pbVar18) {
          uStack_60 = 0;
          uVar17 = uStack_60;
LAB_18015a541:
          uStack_60 = uVar17;
          local_68 = (undefined8 *)0x0;
        }
        else {
          if (*pbVar12 == 0x2d) {
            uVar17 = 1;
LAB_18015a4c9:
            pbVar12 = param_2 + 2;
          }
          else {
            if (*pbVar12 == 0x3d) {
              uVar17 = 2;
              goto LAB_18015a4c9;
            }
            uVar17 = 0;
          }
          if ((pbVar12 == pbVar18) || (iVar10 = isdigit((uint)*pbVar12), iVar10 == 0))
          goto LAB_18015a541;
          puVar16 = (undefined8 *)(longlong)((char)*pbVar12 + -0x30);
          local_res10 = puVar16;
          pbVar12 = pbVar12 + 1;
          if (pbVar12 != pbVar18) {
            do {
              iVar10 = isdigit((uint)*pbVar12);
              if (iVar10 == 0) break;
              puVar16 = (undefined8 *)((longlong)((char)*pbVar12 + -0x30) + (longlong)puVar16 * 10);
              pbVar12 = pbVar12 + 1;
            } while (pbVar12 != pbVar18);
            local_res10 = puVar16;
          }
          ppuVar11 = &local_res20;
          if (puVar16 < (undefined8 *)0x81) {
            ppuVar11 = &local_res10;
          }
          local_68 = *ppuVar11;
          local_res10 = puVar16;
          uStack_60 = uVar17;
        }
        puVar16 = puVar14;
        if (pbVar12 == pbVar18) break;
        local_58 = (undefined4)local_68;
        uStack_54 = local_68._4_4_;
        uStack_50 = uStack_60;
        uStack_4c = uStack_5c;
        FUN_180158ed0(puVar13,*pbVar12,&local_58);
        param_2 = pbVar12;
      }
      else {
        if (puVar14 == (undefined8 *)0x0) {
          ppuVar11 = (undefined8 **)FUN_18015a050(&local_78);
          pvVar9 = local_78;
          if (&local_res18 != ppuVar11) {
            puVar14 = *ppuVar11;
            *ppuVar11 = (undefined8 *)0x0;
            local_res18 = puVar14;
          }
          if (local_78 != (void *)0x0) {
            if (0xf < *(ulonglong *)((longlong)local_78 + 0x30)) {
              operator_delete(*(void **)((longlong)local_78 + 0x18));
            }
            *(undefined8 *)((longlong)pvVar9 + 0x30) = 0xf;
            *(undefined8 *)((longlong)pvVar9 + 0x28) = 0;
            *(undefined1 *)((longlong)pvVar9 + 0x18) = 0;
            operator_delete(pvVar9);
          }
        }
        bVar3 = *param_2;
        puVar16 = puVar14 + 3;
        if (-puVar14[5] - 1 < 2) {
          std::_Xlength_error("string too long");
          goto LAB_18015a724;
        }
        uVar2 = puVar14[5] + 1;
        if (uVar2 == 0xffffffffffffffff) {
          std::_Xlength_error("string too long");
          pcVar8 = (code *)swi(3);
          (*pcVar8)();
          return;
        }
        if ((ulonglong)puVar14[6] < uVar2) {
          FUN_180006770(puVar16,uVar2);
LAB_18015a626:
          puVar13 = local_res8;
          if (uVar2 != 0) goto LAB_18015a62b;
        }
        else {
          if (uVar2 == 0) {
            puVar14[5] = 0;
            puVar13 = puVar16;
            if (0xf < (ulonglong)puVar14[6]) {
              puVar13 = (undefined8 *)*puVar16;
            }
            *(undefined1 *)puVar13 = 0;
            goto LAB_18015a626;
          }
LAB_18015a62b:
          puVar13 = puVar16;
          if (0xf < (ulonglong)puVar14[6]) {
            puVar13 = (undefined8 *)*puVar16;
          }
          *(byte *)(puVar14[5] + (longlong)puVar13) = bVar3;
          puVar14[5] = uVar2;
          if (0xf < (ulonglong)puVar14[6]) {
            puVar16 = (undefined8 *)*puVar16;
          }
          *(undefined1 *)(uVar2 + (longlong)puVar16) = 0;
          puVar13 = local_res8;
        }
      }
      param_2 = param_2 + 1;
      puVar16 = puVar14;
    } while (param_2 != pbVar18);
    puVar14 = (undefined8 *)0x0;
    if (puVar16 != (undefined8 *)0x0) {
      puVar14 = (undefined8 *)0x0;
      local_res18 = (undefined8 *)0x0;
      ppuVar11 = (undefined8 **)param_1[0x10];
      puVar13 = puVar16;
      local_res8 = puVar16;
      if ((&local_res8 < ppuVar11) && (ppuVar5 = (undefined8 **)*puVar1, ppuVar5 <= &local_res8)) {
        if (ppuVar11 == (undefined8 **)param_1[0x11]) {
          FUN_18015a230(puVar1);
        }
        puVar16 = (undefined8 *)(*puVar1 + ((longlong)&local_res8 - (longlong)ppuVar5 >> 3) * 8);
        puVar6 = (undefined8 *)param_1[0x10];
        if (puVar6 != (undefined8 *)0x0) {
          uVar7 = *puVar16;
          *puVar16 = 0;
          *puVar6 = uVar7;
          puVar13 = local_res8;
        }
      }
      else {
        if (ppuVar11 == (undefined8 **)param_1[0x11]) {
          FUN_18015a230(puVar1);
        }
        if ((undefined8 *)param_1[0x10] != (undefined8 *)0x0) {
          puVar13 = (undefined8 *)0x0;
          *(undefined8 *)param_1[0x10] = puVar16;
        }
      }
      param_1[0x10] = param_1[0x10] + 8;
      if (puVar13 != (undefined8 *)0x0) {
        (**(code **)*puVar13)(puVar13,1);
      }
    }
  }
LAB_18015a724:
  if (puVar14 != (undefined8 *)0x0) {
    if (0xf < (ulonglong)puVar14[6]) {
      operator_delete((void *)puVar14[3]);
    }
    puVar14[6] = 0xf;
    puVar14[5] = 0;
    *(undefined1 *)(puVar14 + 3) = 0;
    operator_delete(puVar14);
  }
  return;
}

