
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180580b00(undefined8 param_1,undefined8 *param_2,ulonglong param_3,undefined8 param_4,
                  ulonglong param_5,longlong param_6)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  longlong *plVar4;
  undefined8 *puVar5;
  char cVar6;
  uint uVar7;
  undefined4 uVar8;
  undefined8 uVar9;
  undefined *puVar10;
  longlong lVar11;
  longlong lVar12;
  int iVar13;
  undefined4 extraout_XMM0_Da;
  undefined4 extraout_XMM0_Da_00;
  undefined4 extraout_XMM0_Da_01;
  undefined1 auStack_138 [32];
  undefined4 uStack_118;
  longlong lStack_110;
  undefined4 uStack_108;
  undefined8 uStack_100;
  undefined4 uStack_f8;
  undefined4 uStack_f0;
  undefined4 uStack_e8;
  undefined4 uStack_e0;
  undefined4 uStack_d8;
  undefined4 uStack_d0;
  ulonglong uStack_c8;
  undefined4 uStack_c0;
  undefined4 uStack_b8;
  undefined4 uStack_b0;
  undefined4 uStack_a8;
  uint uStack_98;
  undefined4 uStack_94;
  undefined4 auStack_90 [2];
  ulonglong uStack_88;
  longlong lStack_80;
  undefined4 uStack_78;
  undefined4 uStack_74;
  undefined4 uStack_70;
  undefined4 uStack_6c;
  undefined8 *puStack_68;
  undefined8 uStack_60;
  undefined8 uStack_58;
  undefined8 uStack_50;
  undefined8 uStack_48;
  undefined8 uStack_40;
  undefined4 uStack_38;
  ulonglong uStack_30;
  
  uStack_60 = 0xfffffffffffffffe;
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_138;
  uStack_88 = param_3;
  puStack_68 = param_2;
  if ((param_3 == 0) || (param_6 == 0)) goto code_r0x0001805812d6;
  uStack_58 = 0;
  uStack_50 = 0;
  uStack_48 = 0;
  uStack_40 = 0;
  uStack_38 = 0;
  if (param_5 == 0) {
    uStack_a8 = 1;
    uStack_b0 = 0x800;
    uStack_b8 = 0x24;
    uStack_c0 = 0;
    uStack_c8 = 0;
    uStack_d0 = 0;
    uStack_d8 = 8;
    uStack_e0 = 0xfffffff1;
    uStack_e8 = 0;
    uStack_f0 = 0;
    uStack_f8 = 8;
    uStack_100 = 0;
    uStack_108 = 0;
    lStack_110 = 0;
    uStack_118 = 0;
    uVar7 = FUN_1807392c0(*param_2,param_3,&uStack_58,0);
    uStack_98 = uVar7;
    if (uVar7 != 0) {
      cVar6 = FUN_18057a5b0(4);
      if (cVar6 != '\0') {
        uVar9 = FUN_18057a310();
        lStack_110 = CONCAT44(lStack_110._4_4_,uVar7);
        uStack_118 = 0xe8d;
        FUN_18057a4b0(uVar9,4,&UNK_1807c9660,&UNK_1807c9e18);
      }
      uStack_98 = 0xe0000201;
      uStack_74 = 0xe0000201;
      func_0x0001807464e2(&uStack_74,&UNK_18084e2c8);
    }
  }
  else {
    lVar12 = -1;
    do {
      lVar12 = lVar12 + 1;
    } while (*(char *)(param_5 + lVar12) != '\0');
    if (lVar12 == 0) {
      uStack_a8 = 1;
      uStack_b0 = 0x800;
      uStack_b8 = 0x24;
      uStack_c0 = 0;
      uStack_c8 = 0;
      uStack_d0 = 0;
      uStack_d8 = 8;
      uStack_e0 = 0xfffffff1;
      uStack_e8 = 0;
      uStack_f0 = 0;
      uStack_f8 = 8;
      uStack_100 = 0;
      uStack_108 = 0;
      lStack_110 = 0;
      uStack_118 = 0;
      uVar7 = FUN_1807392c0(*param_2,param_3,&uStack_58,0);
      param_5 = (ulonglong)uVar7;
      uStack_98 = uVar7;
      if (uVar7 == 0) goto code_r0x000180580efb;
      cVar6 = FUN_18057a5b0(4);
      if (cVar6 != '\0') {
        uVar9 = FUN_18057a310();
        lStack_110 = CONCAT44(lStack_110._4_4_,uVar7);
        uStack_118 = 0xe9a;
        FUN_18057a4b0(uVar9,4,&UNK_1807c9660,&UNK_1807c9e18);
      }
      uStack_98 = 0xe0000201;
      uStack_78 = 0xe0000201;
      func_0x0001807464e2(&uStack_78,&UNK_18084e2c8);
    }
    if (&stack0x00000000 == (undefined1 *)0x80) {
      uStack_98 = 0xe0000001;
      cVar6 = FUN_18057a5b0(4);
      if (cVar6 != '\0') {
        uVar9 = FUN_18057a310();
        lStack_110 = CONCAT44(lStack_110._4_4_,0xe0000001);
        uStack_118 = 0xea4;
        FUN_18057a4b0(uVar9,4,&UNK_1807c97d0,&UNK_1807c9e18);
      }
      uStack_70 = 0xe0000001;
      func_0x0001807464e2(0x10,&UNK_18084e2c8);
      goto code_r0x0001805812d6;
    }
    uVar8 = func_0x0001807399c0(0,param_6 + 4,8);
    iVar13 = 0;
    if (0 < *(int *)(param_6 + 0xc)) {
      lStack_80 = 0;
      do {
        uVar8 = func_0x0001807399c0(uVar8,(longlong)iVar13 * 0x210 + *(longlong *)(param_6 + 0x10),
                                    0x200);
        uVar8 = func_0x0001807399c0(uVar8,*(undefined8 *)
                                           (lStack_80 + 0x200 + *(longlong *)(param_6 + 0x10)),
                                    *(undefined4 *)
                                     (lStack_80 + 0x208 + *(longlong *)(param_6 + 0x10)));
        iVar13 = iVar13 + 1;
        lStack_80 = lStack_80 + 0x210;
      } while (iVar13 < *(int *)(param_6 + 0xc));
    }
    uStack_a8 = 1;
    uStack_b0 = 0x800;
    uStack_b8 = 0x24;
    uStack_d0 = 0;
    uStack_d8 = 8;
    uStack_e0 = 0xfffffff1;
    uStack_e8 = 0;
    uStack_f0 = 0;
    uStack_f8 = 8;
    uStack_100 = 0;
    uStack_108 = 0;
    lStack_110 = 0;
    uStack_118 = 0;
    uStack_c8 = param_5;
    uStack_c0 = uVar8;
    uVar7 = FUN_1807392c0(*param_2,uStack_88,&uStack_58,0);
    uStack_98 = uVar7;
    if (uVar7 != 0) {
      cVar6 = FUN_18057a5b0(4);
      if (cVar6 != '\0') {
        uVar9 = FUN_18057a310();
        lStack_110 = CONCAT44(lStack_110._4_4_,uVar7);
        uStack_118 = 0xeac;
        FUN_18057a4b0(uVar9,4,&UNK_1807c9660,&UNK_1807c9e18);
      }
      uStack_98 = 0xe0000201;
      uStack_6c = 0xe0000201;
      func_0x0001807464e2(&uStack_6c,&UNK_18084e2c8);
    }
  }
code_r0x000180580efb:
  iVar13 = 0;
  lVar12 = 8;
  uStack_98 = FUN_180739850(*param_2,param_6 + 4,8);
  if (uStack_98 == 0) {
    for (; puVar5 = puStack_68, uStack_98 = 0, iVar13 < *(int *)(param_6 + 0xc); iVar13 = iVar13 + 1
        ) {
      lVar11 = (longlong)iVar13 * 0x210;
      uStack_98 = FUN_180739850(*puStack_68,*(longlong *)(param_6 + 0x10) + lVar11,0x200);
      if (uStack_98 != 0) {
        uStack_94 = 0;
        cVar6 = FUN_180581310(extraout_XMM0_Da_00,&uStack_94);
        uVar8 = 0xe0000205;
        if (cVar6 != '\0') {
          uVar8 = uStack_94;
        }
        uStack_98 = uVar8;
        cVar6 = FUN_18057a5b0(4);
        if (cVar6 != '\0') {
          uVar9 = FUN_18057a310();
          lStack_110 = CONCAT44(lStack_110._4_4_,uVar8);
          uStack_118 = 0xec6;
          puVar10 = &UNK_1807c9e88;
code_r0x0001805810d2:
          FUN_18057a4b0(uVar9,4,puVar10,&UNK_1807c9e18);
        }
        break;
      }
      lVar12 = lVar12 + 0x200;
      uStack_98 = FUN_180739850(*puVar5,*(undefined8 *)
                                         (*(longlong *)(param_6 + 0x10) + 0x200 + lVar11),
                                *(undefined4 *)(*(longlong *)(param_6 + 0x10) + 0x208 + lVar11));
      if (uStack_98 != 0) {
        uStack_88 = uStack_88 & 0xffffffff00000000;
        cVar6 = FUN_180581310(extraout_XMM0_Da_01,&uStack_88);
        uVar8 = 0xe0000205;
        if (cVar6 != '\0') {
          uVar8 = (undefined4)uStack_88;
        }
        uStack_98 = uVar8;
        cVar6 = FUN_18057a5b0(4);
        if (cVar6 != '\0') {
          uVar9 = FUN_18057a310();
          lStack_110 = CONCAT44(lStack_110._4_4_,uVar8);
          uStack_118 = 0xecf;
          puVar10 = &UNK_1807c9ec8;
          goto code_r0x0001805810d2;
        }
        break;
      }
      lVar12 = lVar12 + *(int *)(*(longlong *)(param_6 + 0x10) + 0x208 + lVar11);
    }
    if ((uRam00000001808793b0 & 1) == 0) {
      uRam00000001808793b0 = uRam00000001808793b0 | 1;
      uRam0000000180879360 = 1;
      lRam0000000180879368 = 0;
      plRam0000000180879370 = (longlong *)0x0;
      uRam0000000180879378 = 0;
      uRam0000000180879380 = 0;
      uRam0000000180879388 = 0;
      uRam0000000180879390 = 0;
      uRam0000000180879398 = 0;
      uRam00000001808793a0 = 0;
      FUN_180745c88(&UNK_18075e4e0);
    }
    plVar4 = plRam0000000180879370;
    lVar11 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
    }
    if (lVar11 == 0) {
      if (plVar4 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar4 + 1;
        lVar12 = *plVar1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)lVar12 == 1) {
          (**(code **)*plVar4)(plVar4);
          LOCK();
          piVar2 = (int *)((longlong)plVar4 + 0xc);
          iVar13 = *piVar2;
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (iVar13 == 1) {
            (**(code **)(*plVar4 + 8))(plVar4);
          }
        }
      }
    }
    else {
      iVar13 = *(int *)(lVar11 + 0x40);
      if (plVar4 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar4 + 1;
        lVar11 = *plVar1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)lVar11 == 1) {
          (**(code **)*plVar4)(plVar4);
          LOCK();
          piVar2 = (int *)((longlong)plVar4 + 0xc);
          iVar3 = *piVar2;
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (iVar3 == 1) {
            (**(code **)(*plVar4 + 8))(plVar4);
          }
        }
      }
      if (iVar13 < 3) {
        if ((uRam00000001808793b0 & 1) == 0) {
          uRam00000001808793b0 = uRam00000001808793b0 | 1;
          uRam0000000180879360 = 1;
          lRam0000000180879368 = 0;
          plRam0000000180879370 = (longlong *)0x0;
          uRam0000000180879378 = 0;
          uRam0000000180879380 = 0;
          uRam0000000180879388 = 0;
          uRam0000000180879390 = 0;
          uRam0000000180879398 = 0;
          uRam00000001808793a0 = 0;
          FUN_180745c88(&UNK_18075e4e0);
        }
        uStack_118 = 0xed5;
        lStack_110 = lVar12;
        FUN_18057a4b0(0x180879360,2,&UNK_1807c9f08,&UNK_1807c9e18);
      }
    }
  }
  else {
    auStack_90[0] = 0;
    cVar6 = FUN_180581310(extraout_XMM0_Da,auStack_90);
    uVar8 = 0xe0000205;
    if (cVar6 != '\0') {
      uVar8 = auStack_90[0];
    }
    uStack_98 = uVar8;
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      uVar9 = FUN_18057a310();
      lStack_110 = CONCAT44(lStack_110._4_4_,uVar8);
      uStack_118 = 0xebb;
      FUN_18057a4b0(uVar9,4,&UNK_1807c9e48,&UNK_1807c9e18);
    }
  }
  func_0x000180738c00(*puStack_68);
code_r0x0001805812d6:
  FUN_180745b60(uStack_30 ^ (ulonglong)auStack_138);
  return;
}

