
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong FUN_180046700(undefined8 param_1,undefined4 param_2,undefined4 *param_3,int param_4,
                       int *param_5)

{
  longlong *plVar1;
  int *piVar2;
  ulonglong uVar3;
  char cVar4;
  uint uVar5;
  longlong lVar6;
  undefined8 uVar8;
  undefined8 *puVar9;
  undefined1 *puVar10;
  undefined8 *puVar11;
  int iVar12;
  undefined8 *puVar13;
  undefined8 **ppuVar14;
  undefined4 *puVar15;
  uint uVar16;
  longlong *plVar17;
  ulonglong uVar18;
  ulonglong uVar19;
  ulonglong uVar20;
  undefined1 *puVar21;
  undefined8 *puVar22;
  char *pcVar23;
  ulonglong uVar24;
  undefined1 auStack_f8 [32];
  undefined4 local_d8;
  int local_d0;
  int local_c8;
  undefined8 *local_b8;
  undefined8 local_b0;
  undefined4 *local_a8;
  undefined8 *local_a0;
  longlong local_98;
  longlong *local_90;
  undefined8 *local_88;
  undefined8 *local_80;
  undefined8 local_78;
  undefined8 *local_70;
  undefined1 local_68;
  undefined7 uStack_67;
  ulonglong local_58;
  ulonglong local_50;
  ulonglong local_48;
  longlong lVar7;
  
  local_78 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_f8;
  local_a8 = param_3;
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  FUN_1801115d0(&DAT_1802b2890,&local_98,param_2);
  if (local_98 == 0) {
    uVar24 = 0xe0000322;
    goto LAB_180046ae1;
  }
  uVar24 = 0;
  local_b8 = (undefined8 *)0x0;
  local_b0 = 0;
  local_b8 = (undefined8 *)FUN_180070560();
  FUN_1800a2fb0(local_98,&local_b8);
  *param_5 = param_4;
  iVar12 = (int)local_b0;
  if (param_4 == 0) {
    *param_5 = iVar12;
LAB_180046825:
    uVar24 = 0xe0000012;
    puVar9 = local_b8;
  }
  else {
    pcVar23 = (char *)(local_a8 + 1);
    lVar6 = -1;
    do {
      lVar7 = lVar6;
      lVar6 = lVar7 + 1;
    } while (pcVar23[lVar6] != '\0');
    puVar9 = local_b8;
    if (lVar6 == 0) {
      if (param_4 < iVar12) {
        cVar4 = FUN_18001dbc0((int)lVar7 + 5);
        if (cVar4 != '\0') {
          uVar8 = FUN_18001db50();
          local_d8 = 0x67f;
          local_d0 = param_4;
          local_c8 = iVar12;
          FUN_180015b40(uVar8,4,
                        "[%s@%d] GetGroupIOReportMode input io size = %d, real group io size = %d",
                        "CControlDelegate::GetGroupIOReportMode");
        }
        goto LAB_180046825;
      }
      puVar11 = (undefined8 *)*local_b8;
      puVar15 = local_a8;
      uVar18 = uVar24;
      local_a0 = puVar11;
      if (0 < param_4) {
        do {
          puVar9 = local_b8;
          if (puVar11 == local_b8) break;
          plVar17 = puVar11 + 4;
          if (0xf < (ulonglong)puVar11[7]) {
            plVar17 = (longlong *)*plVar17;
          }
          FUN_180070ce0(local_a8 + (longlong)(int)uVar18 * 0x21 + 1,&DAT_18021dae0,plVar17);
          *puVar15 = *(undefined4 *)(puVar11 + 8);
          if (*(char *)((longlong)puVar11 + 0x19) == '\0') {
            puVar9 = (undefined8 *)puVar11[2];
            if (*(char *)((longlong)puVar9 + 0x19) == '\0') {
              cVar4 = *(char *)((longlong)*puVar9 + 0x19);
              puVar11 = puVar9;
              puVar9 = (undefined8 *)*puVar9;
              while (local_a0 = puVar11, cVar4 == '\0') {
                cVar4 = *(char *)((longlong)*puVar9 + 0x19);
                puVar11 = puVar9;
                puVar9 = (undefined8 *)*puVar9;
              }
            }
            else {
              cVar4 = *(char *)((longlong)puVar11[1] + 0x19);
              puVar22 = (undefined8 *)puVar11[1];
              puVar9 = puVar11;
              while ((puVar11 = puVar22, local_a0 = puVar11, cVar4 == '\0' &&
                     (puVar9 == (undefined8 *)puVar11[2]))) {
                cVar4 = *(char *)((longlong)puVar11[1] + 0x19);
                puVar22 = (undefined8 *)puVar11[1];
                puVar9 = puVar11;
              }
            }
          }
          uVar16 = (int)uVar18 + 1;
          uVar18 = (ulonglong)uVar16;
          puVar15 = puVar15 + 0x21;
          puVar9 = local_b8;
        } while ((int)uVar16 < *param_5);
      }
    }
    else if (0 < param_4) {
      local_a8 = (undefined4 *)0x0;
      local_a0 = (undefined8 *)(longlong)param_4;
      do {
        uVar18 = 0xffffffffffffffff;
        local_50 = 0xf;
        local_58 = 0;
        local_68 = 0;
        cVar4 = *pcVar23;
        uVar20 = uVar24;
        while (cVar4 != '\0') {
          uVar18 = uVar18 + 1;
          uVar20 = uVar18;
          cVar4 = pcVar23[uVar18];
        }
        FUN_180006300(&local_68,pcVar23,uVar20);
        uVar18 = local_58;
        puVar11 = (undefined8 *)local_b8[1];
        puVar21 = (undefined1 *)CONCAT71(uStack_67,local_68);
        uVar20 = local_50;
        puVar22 = local_b8;
        puVar9 = local_b8;
        if (*(char *)((longlong)puVar11 + 0x19) == '\0') {
          do {
            puVar9 = puVar11 + 4;
            puVar10 = &local_68;
            if (0xf < uVar20) {
              puVar10 = puVar21;
            }
            uVar3 = puVar11[6];
            if (0xf < (ulonglong)puVar11[7]) {
              puVar9 = (undefined8 *)*puVar9;
            }
            uVar19 = uVar18;
            if (uVar3 < uVar18) {
              uVar19 = uVar3;
            }
            uVar5 = 0;
            uVar16 = uVar5;
            if (uVar19 != 0) {
              uVar16 = memcmp(puVar9,puVar10,uVar19);
              puVar21 = (undefined1 *)CONCAT71(uStack_67,local_68);
              uVar20 = local_50;
            }
            puVar9 = local_b8;
            if (uVar16 == 0) {
              if (uVar3 < uVar18) {
                uVar16 = 0xffffffff;
              }
              else {
                uVar16 = (uint)(uVar3 != uVar18);
              }
            }
            if ((int)uVar16 < 0) {
              puVar13 = (undefined8 *)puVar11[2];
            }
            else {
              puVar13 = (undefined8 *)*puVar11;
              puVar22 = puVar11;
            }
            puVar11 = puVar13;
          } while (*(char *)((longlong)puVar13 + 0x19) == '\0');
          if (puVar22 == local_b8) goto LAB_180046a6b;
          puVar11 = puVar22 + 4;
          uVar3 = puVar22[6];
          if (0xf < (ulonglong)puVar22[7]) {
            puVar11 = (undefined8 *)*puVar11;
          }
          puVar10 = &local_68;
          if (0xf < uVar20) {
            puVar10 = puVar21;
          }
          uVar19 = uVar3;
          if (uVar18 < uVar3) {
            uVar19 = uVar18;
          }
          if (uVar19 != 0) {
            uVar5 = memcmp(puVar10,puVar11,uVar19);
            puVar21 = (undefined1 *)CONCAT71(uStack_67,local_68);
            uVar20 = local_50;
          }
          if (uVar5 == 0) {
            if (uVar18 < uVar3) {
              uVar5 = 0xffffffff;
            }
            else {
              uVar5 = (uint)(uVar18 != uVar3);
            }
          }
          if ((int)uVar5 < 0) goto LAB_180046a6b;
          local_88 = puVar22;
          ppuVar14 = &local_88;
        }
        else {
LAB_180046a6b:
          local_80 = puVar9;
          ppuVar14 = &local_80;
        }
        puVar11 = *ppuVar14;
        local_70 = puVar11;
        if (0xf < uVar20) {
          operator_delete(puVar21);
          puVar9 = local_b8;
        }
        if (puVar11 == puVar9) {
          uVar24 = 0xe000001f;
          break;
        }
        *(undefined4 *)(pcVar23 + -4) = *(undefined4 *)(puVar11 + 8);
        local_a8 = (undefined4 *)((longlong)local_a8 + 1);
        pcVar23 = pcVar23 + 0x84;
      } while ((longlong)local_a8 < (longlong)local_a0);
    }
  }
  FUN_1800201d0(&local_b8,&local_a8,*puVar9,puVar9);
  operator_delete(local_b8);
LAB_180046ae1:
  plVar17 = local_90;
  if (local_90 != (longlong *)0x0) {
    LOCK();
    plVar1 = local_90 + 1;
    lVar6 = *plVar1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)lVar6 == 1) {
      (**(code **)*local_90)(local_90);
      LOCK();
      piVar2 = (int *)((longlong)plVar17 + 0xc);
      iVar12 = *piVar2;
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (iVar12 == 1) {
        (**(code **)(*local_90 + 8))();
      }
    }
  }
  return uVar24;
}

