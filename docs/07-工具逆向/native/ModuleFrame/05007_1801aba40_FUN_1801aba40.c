
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801aba40(longlong param_1)

{
  longlong lVar1;
  ulonglong *puVar2;
  undefined1 uVar3;
  char cVar4;
  undefined4 uVar5;
  longlong *plVar6;
  undefined8 *puVar7;
  longlong lVar8;
  longlong lVar9;
  int *piVar10;
  undefined8 *puVar11;
  undefined8 uVar12;
  ulonglong uVar13;
  undefined8 **ppuVar14;
  longlong lVar15;
  longlong *plVar16;
  longlong *plVar17;
  longlong lVar18;
  undefined8 *puVar19;
  bool bVar20;
  undefined1 auStack_208 [32];
  undefined8 ***local_1e8;
  undefined1 *local_1e0;
  undefined8 *local_1d8;
  int local_1d0;
  undefined1 local_1c8;
  undefined1 local_1c7 [7];
  undefined8 *local_1c0;
  undefined8 **local_1b8;
  longlong local_1b0;
  undefined8 *local_1a8;
  longlong local_1a0;
  int local_198 [2];
  longlong local_190 [4];
  undefined8 *local_170;
  longlong *local_168 [2];
  int local_158 [2];
  undefined8 uStack_150;
  undefined8 local_138;
  undefined8 uStack_130;
  undefined8 local_128;
  int local_120 [2];
  undefined8 local_118;
  undefined8 local_108;
  undefined8 uStack_100;
  undefined8 local_f8;
  undefined1 local_f0 [16];
  undefined1 local_e0 [16];
  undefined8 *local_d0;
  int iStack_c8;
  undefined8 local_c0;
  ulonglong uStack_b8;
  undefined1 local_b0;
  undefined7 uStack_af;
  undefined8 local_a0;
  ulonglong local_98;
  undefined1 local_90;
  undefined7 uStack_8f;
  undefined8 local_80;
  ulonglong local_78;
  int local_70;
  int iStack_6c;
  int iStack_68;
  int iStack_64;
  int local_60;
  int iStack_5c;
  int iStack_58;
  int iStack_54;
  int local_50;
  int iStack_4c;
  int iStack_48;
  int iStack_44;
  ulonglong local_38;
  
  local_128 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_208;
  puVar19 = (undefined8 *)0x0;
  local_1c0 = (undefined8 *)((ulonglong)local_1c0 & 0xffffffff00000000);
  lVar1 = param_1 + 0x38;
  local_1a0 = param_1;
  plVar6 = (longlong *)(**(code **)(**(longlong **)(param_1 + 0x50) + 0xa8))();
  local_78 = 0xf;
  local_80 = 0;
  local_90 = 0;
  FUN_180006300(&local_90,&DAT_1802094e8,3);
  puVar7 = (undefined8 *)
           (**(code **)(**(longlong **)(param_1 + 0x50) + 0xb0))
                     (*(longlong **)(param_1 + 0x50),local_f0);
  lVar8 = FUN_1801837b0(*puVar7,&local_90);
  local_1b0 = lVar8;
  if (0xf < local_78) {
    operator_delete((void *)CONCAT71(uStack_8f,local_90));
  }
  local_78 = 0xf;
  local_80 = 0;
  local_90 = 0;
  local_98 = 0xf;
  local_a0 = 0;
  local_b0 = 0;
  FUN_180006300(&local_b0,"value",5);
  puVar7 = (undefined8 *)
           (**(code **)(**(longlong **)(param_1 + 0x50) + 0xb0))
                     (*(longlong **)(param_1 + 0x50),local_e0);
  lVar9 = FUN_1801837b0(*puVar7,&local_b0);
  if (0xf < local_98) {
    operator_delete((void *)CONCAT71(uStack_af,local_b0));
  }
  local_98 = 0xf;
  local_a0 = 0;
  local_b0 = 0;
  FUN_1801ad420(lVar1,local_198);
LAB_1801abba0:
  if (*(char *)(param_1 + 0x44) == '\0') {
    local_d0 = (undefined8 *)0x0;
    uStack_b8 = 0;
    local_120[0] = 2;
    local_118 = 0;
    local_108 = local_c0;
    uStack_100 = 0;
    local_f8 = 0;
    piVar10 = local_120;
  }
  else {
    local_158[0] = 1;
    uStack_150 = 0;
    local_138 = 0;
    uStack_130 = **(undefined8 **)(param_1 + 0x48);
    piVar10 = local_158;
  }
  local_70 = *piVar10;
  iStack_6c = piVar10[1];
  iStack_68 = (int)*(longlong *)(piVar10 + 2);
  iStack_64 = piVar10[3];
  local_60 = piVar10[4];
  iStack_5c = piVar10[5];
  iStack_58 = piVar10[6];
  iStack_54 = piVar10[7];
  local_50 = piVar10[8];
  iStack_4c = piVar10[9];
  iStack_48 = piVar10[10];
  iStack_44 = piVar10[0xb];
  if (local_198[0] == local_70) {
    if (local_198[0] == 0) goto LAB_1801abc7e;
    if (local_198[0] == 1) {
      bVar20 = local_170 == *(undefined8 **)(piVar10 + 10);
    }
    else {
      bVar20 = local_190[0] == *(longlong *)(piVar10 + 2);
    }
    if (bVar20) goto LAB_1801abc7e;
  }
  if (local_198[0] == 1) {
    lVar15 = local_170[4];
  }
  else {
    lVar15 = *(longlong *)(local_190[0] + 0x10);
  }
  FUN_1801a9230(lVar15 + 0x10);
  if (local_198[0] == 1) {
    local_170 = (undefined8 *)*local_170;
  }
  else {
    FUN_1801a89c0(local_190);
  }
  goto LAB_1801abba0;
LAB_1801abc7e:
  FUN_1801ad650(lVar1);
  lVar15 = *(longlong *)(*(longlong *)(param_1 + 0x10) + 0x10);
  lVar18 = param_1;
  if (lVar15 != 0) {
    puVar19 = (undefined8 *)(lVar15 + 8);
  }
  do {
    lVar15 = *(longlong *)(*(longlong *)(lVar18 + 0x10) + 0x10);
    puVar7 = (undefined8 *)(lVar15 + 8);
    if (lVar15 == 0) {
      puVar7 = (undefined8 *)0x0;
    }
    if (puVar19 == puVar7 + *(int *)(*(longlong *)(lVar18 + 0x10) + 8)) {
      return;
    }
    local_1d0 = 0;
    puVar7 = local_1d8;
    switch(*(undefined4 *)(&DAT_18020a030 + (longlong)*(int *)(lVar8 + 0x3c) * 4)) {
    case 1:
      uVar5 = (**(code **)(*plVar6 + 0x80))(plVar6,*puVar19,lVar8);
      puVar7 = local_1d8;
      if (local_1d0 != 1) {
        if ((local_1d0 == 9) && (local_1d8 != (undefined8 *)0x0)) {
          if (0xf < (ulonglong)local_1d8[3]) {
            operator_delete((void *)*local_1d8);
          }
          puVar7[3] = 0xf;
          puVar7[2] = 0;
          *(undefined1 *)puVar7 = 0;
          operator_delete(puVar7);
        }
        local_1d0 = 1;
      }
      local_1d8 = (undefined8 *)CONCAT44(local_1d8._4_4_,uVar5);
      puVar7 = local_1d8;
      break;
    case 2:
      puVar7 = (undefined8 *)(**(code **)(*plVar6 + 0x88))(plVar6,*puVar19,lVar8);
      puVar11 = local_1d8;
      if (local_1d0 != 2) {
        if ((local_1d0 == 9) && (local_1d8 != (undefined8 *)0x0)) {
          if (0xf < (ulonglong)local_1d8[3]) {
            operator_delete((void *)*local_1d8);
          }
          puVar11[3] = 0xf;
          puVar11[2] = 0;
          *(undefined1 *)puVar11 = 0;
          operator_delete(puVar11);
        }
        local_1d0 = 2;
      }
      break;
    case 3:
      uVar5 = (**(code **)(*plVar6 + 0x90))(plVar6,*puVar19,lVar8);
      puVar7 = local_1d8;
      if (local_1d0 != 3) {
        if ((local_1d0 == 9) && (local_1d8 != (undefined8 *)0x0)) {
          if (0xf < (ulonglong)local_1d8[3]) {
            operator_delete((void *)*local_1d8);
          }
          puVar7[3] = 0xf;
          puVar7[2] = 0;
          *(undefined1 *)puVar7 = 0;
          operator_delete(puVar7);
        }
        local_1d0 = 3;
      }
      local_1d8 = (undefined8 *)CONCAT44(local_1d8._4_4_,uVar5);
      puVar7 = local_1d8;
      break;
    case 4:
      puVar7 = (undefined8 *)(**(code **)(*plVar6 + 0x98))(plVar6,*puVar19,lVar8);
      puVar11 = local_1d8;
      if (local_1d0 != 4) {
        if ((local_1d0 == 9) && (local_1d8 != (undefined8 *)0x0)) {
          if (0xf < (ulonglong)local_1d8[3]) {
            operator_delete((void *)*local_1d8);
          }
          puVar11[3] = 0xf;
          puVar11[2] = 0;
          *(undefined1 *)puVar11 = 0;
          operator_delete(puVar11);
        }
        local_1d0 = 4;
      }
      break;
    case 5:
    case 6:
    case 8:
    case 10:
      local_1c7[0] = 0;
      uVar12 = FUN_180193b80(&local_70,3,
                             "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\map_field.cc",
                             0x186);
      uVar12 = FUN_180193d70(uVar12,"Can\'t get here.");
      FUN_180193ca0(local_1c7,uVar12);
      FUN_180193c40(&local_70);
      puVar7 = local_1d8;
      break;
    case 7:
      uVar3 = (**(code **)(*plVar6 + 0xb0))(plVar6,*puVar19,lVar8);
      puVar7 = local_1d8;
      if (local_1d0 != 7) {
        if ((local_1d0 == 9) && (local_1d8 != (undefined8 *)0x0)) {
          if (0xf < (ulonglong)local_1d8[3]) {
            operator_delete((void *)*local_1d8);
          }
          puVar7[3] = 0xf;
          puVar7[2] = 0;
          *(undefined1 *)puVar7 = 0;
          operator_delete(puVar7);
        }
        local_1d0 = 7;
      }
      local_1d8 = (undefined8 *)CONCAT71(local_1d8._1_7_,uVar3);
      puVar7 = local_1d8;
      break;
    case 9:
      puVar7 = (undefined8 *)(**(code **)(*plVar6 + 0xb8))(plVar6,&local_d0,*puVar19,lVar8);
      if (local_1d0 != 9) {
        local_1d0 = 9;
        puVar11 = operator_new(0x20);
        local_1d8 = (undefined8 *)0x0;
        if (puVar11 != (undefined8 *)0x0) {
          puVar11[3] = 0xf;
          puVar11[2] = 0;
          *(undefined1 *)puVar11 = 0;
          local_1d8 = puVar11;
        }
      }
      if (local_1d8 != puVar7) {
        FUN_180006470(local_1d8,puVar7,0,0xffffffffffffffff);
      }
      puVar7 = local_1d8;
      if (0xf < uStack_b8) {
        operator_delete(local_d0);
        puVar7 = local_1d8;
      }
    }
    local_1d8 = puVar7;
    if (*(char *)(param_1 + 0x44) == '\0') {
      uVar12 = *(undefined8 *)(param_1 + 0x48);
      iStack_c8 = 0;
      FUN_1801a8f60(&local_d0,&local_1d8);
      local_c0 = 0;
      plVar16 = (longlong *)FUN_1801ae510(uVar12,local_158,&local_d0);
      puVar7 = local_d0;
      plVar16 = (longlong *)(*plVar16 + 0x10);
      if ((iStack_c8 == 9) && (local_d0 != (undefined8 *)0x0)) {
        if (0xf < (ulonglong)local_d0[3]) {
          operator_delete((void *)*local_d0);
        }
        puVar7[3] = 0xf;
        puVar7[2] = 0;
        *(undefined1 *)puVar7 = 0;
        operator_delete(puVar7);
      }
    }
    else {
      puVar2 = *(ulonglong **)(param_1 + 0x48);
      uVar13 = FUN_1801a8c00();
      uVar13 = uVar13 & puVar2[7];
      if (puVar2[8] <= uVar13) {
        uVar13 = uVar13 + (-1 - (puVar2[7] >> 1));
      }
      puVar7 = *(undefined8 **)(puVar2[3] + uVar13 * 0x10);
      while( true ) {
        puVar11 = (undefined8 *)*puVar2;
        if (*(undefined8 **)(puVar2[3] + uVar13 * 0x10) != puVar11) {
          puVar11 = (undefined8 *)**(undefined8 **)(puVar2[3] + 8 + uVar13 * 0x10);
        }
        if (puVar7 == puVar11) {
          plVar16 = (longlong *)*puVar2;
          goto LAB_1801ac074;
        }
        cVar4 = FUN_1801a8640(puVar7 + 2,&local_1d8);
        if (cVar4 != '\0') break;
        puVar7 = (undefined8 *)*puVar7;
      }
      cVar4 = FUN_1801a8640(&local_1d8,puVar7 + 2);
      if (cVar4 == '\0') {
        local_1c0 = (undefined8 *)*puVar2;
        ppuVar14 = &local_1c0;
      }
      else {
        local_1a8 = puVar7;
        ppuVar14 = &local_1a8;
      }
      plVar16 = *ppuVar14;
LAB_1801ac074:
      if (plVar16 == (longlong *)*puVar2) {
        local_1b8 = &local_1d8;
        lVar8 = *(longlong *)*puVar2;
        local_1e0 = &local_1c8;
        local_1e8 = &local_1b8;
        lVar15 = FUN_1801a7800(puVar2,lVar8,*(undefined8 *)(lVar8 + 8),&DAT_1802b164b);
        if (puVar2[1] == 0xfffffffffffffffe) {
          std::_Xlength_error("list<T> too long");
          return;
        }
        puVar2[1] = puVar2[1] + 1;
        *(longlong *)(lVar8 + 8) = lVar15;
        **(longlong **)(lVar15 + 8) = lVar15;
        FUN_1801a7a00(puVar2,local_168,*(longlong *)*puVar2 + 0x10);
        plVar16 = local_168[0];
      }
      plVar16 = plVar16 + 4;
    }
    if (*plVar16 == 0) {
      lVar8 = FUN_1801a9170(lVar1,&local_1d8);
      *plVar16 = lVar8;
    }
    lVar8 = *plVar16;
    *(undefined4 *)(lVar8 + 0x18) =
         *(undefined4 *)(&DAT_18020a030 + (longlong)*(int *)(lVar9 + 0x3c) * 4);
    switch(*(undefined4 *)(&DAT_18020a030 + (longlong)*(int *)(lVar9 + 0x3c) * 4)) {
    case 1:
      plVar17 = operator_new(4);
      uVar5 = (**(code **)(*plVar6 + 0x80))(plVar6,*puVar19,lVar9);
      *(undefined4 *)plVar17 = uVar5;
      break;
    case 2:
      plVar17 = operator_new(8);
      lVar15 = (**(code **)(*plVar6 + 0x88))(plVar6,*puVar19,lVar9);
      *plVar17 = lVar15;
      break;
    case 3:
      plVar17 = operator_new(4);
      uVar5 = (**(code **)(*plVar6 + 0x90))(plVar6,*puVar19,lVar9);
      *(undefined4 *)plVar17 = uVar5;
      break;
    case 4:
      plVar17 = operator_new(8);
      lVar15 = (**(code **)(*plVar6 + 0x98))(plVar6,*puVar19,lVar9);
      *plVar17 = lVar15;
      break;
    case 5:
      plVar17 = operator_new(8);
      lVar15 = (**(code **)(*plVar6 + 0xa8))(plVar6,*puVar19,lVar9);
      *plVar17 = lVar15;
      break;
    case 6:
      plVar17 = operator_new(4);
      uVar5 = (**(code **)(*plVar6 + 0xa0))(plVar6,*puVar19,lVar9);
      *(undefined4 *)plVar17 = uVar5;
      break;
    case 7:
      plVar17 = operator_new(1);
      uVar3 = (**(code **)(*plVar6 + 0xb0))(plVar6,*puVar19,lVar9);
      *(undefined1 *)plVar17 = uVar3;
      break;
    case 8:
      plVar17 = operator_new(4);
      uVar5 = (**(code **)(*plVar6 + 200))(plVar6,*puVar19,lVar9);
      *(undefined4 *)plVar17 = uVar5;
      break;
    case 9:
      plVar17 = operator_new(0x20);
      if (plVar17 == (longlong *)0x0) {
        plVar17 = (longlong *)0x0;
      }
      else {
        plVar17[3] = 0xf;
        plVar17[2] = 0;
        *(undefined1 *)plVar17 = 0;
      }
      uVar12 = (**(code **)(*plVar6 + 0xb8))(plVar6,&local_d0,*puVar19);
      FUN_180079060(plVar17,uVar12);
      if (0xf < uStack_b8) {
        operator_delete(local_d0);
      }
      break;
    case 10:
      plVar16 = (longlong *)(**(code **)(*plVar6 + 0xd0))(plVar6,*puVar19,lVar9,0);
      plVar17 = (longlong *)(**(code **)(*plVar16 + 0x18))(plVar16);
      (**(code **)(*plVar17 + 0x80))(plVar17,plVar16);
      break;
    default:
      goto switchD_1801ac1af_default;
    }
    *(longlong **)(lVar8 + 0x10) = plVar17;
switchD_1801ac1af_default:
    puVar7 = local_1d8;
    if ((local_1d0 == 9) && (local_1d8 != (undefined8 *)0x0)) {
      if (0xf < (ulonglong)local_1d8[3]) {
        operator_delete((void *)*local_1d8);
      }
      puVar7[3] = 0xf;
      puVar7[2] = 0;
      *(undefined1 *)puVar7 = 0;
      operator_delete(puVar7);
    }
    puVar19 = puVar19 + 1;
    lVar18 = local_1a0;
    lVar8 = local_1b0;
  } while( true );
}

