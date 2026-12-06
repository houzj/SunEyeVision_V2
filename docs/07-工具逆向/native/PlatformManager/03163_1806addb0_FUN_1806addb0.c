
undefined8 FUN_1806addb0(longlong param_1,longlong param_2,longlong param_3)

{
  longlong *plVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  undefined1 auVar4 [16];
  undefined8 uVar5;
  longlong *plVar6;
  ulonglong uVar7;
  longlong lVar8;
  
  FUN_1806abf40();
  plVar1 = (longlong *)(param_1 + 0x10);
  uVar7 = *(longlong *)*plVar1 + 1;
  uVar3 = ((longlong *)*plVar1)[1];
  if (uVar3 < uVar7) {
    FUN_1806ab9e0(plVar1,uVar3 + uVar7);
  }
  memmove(*plVar1 + *(longlong *)*plVar1 + 0x10,&UNK_1807ecadc);
  *(ulonglong *)*plVar1 = uVar7;
  *(undefined1 *)(*plVar1 + 0x10 + uVar7) = 0;
  lVar8 = -1;
  do {
    lVar8 = lVar8 + 1;
  } while (*(char *)(*(longlong *)(param_2 + 0x38) + 0x10 + lVar8) != '\0');
  FUN_1806abb70(plVar1);
  do {
    if (param_3 == 0) break;
    lVar8 = *(longlong *)*plVar1;
    uVar3 = lVar8 + 1;
    uVar7 = ((longlong *)*plVar1)[1];
    if ((uVar7 < uVar3) && (uVar2 = uVar7 + uVar3, uVar7 < uVar2)) {
      if (uVar2 == 0) {
        plVar6 = (longlong *)0x180879250;
      }
      else {
        auVar4._8_8_ = 0;
        auVar4._0_8_ = uVar2 + 0x1b >> 2;
        uVar5 = SUB168(ZEXT816(4) * auVar4,0);
        if (SUB168(ZEXT816(4) * auVar4,8) != 0) {
          uVar5 = 0xffffffffffffffff;
        }
        plVar6 = (longlong *)func_0x000180745af4(uVar5);
        *plVar6 = lVar8;
        *(undefined1 *)(lVar8 + 0x10 + (longlong)plVar6) = 0;
        plVar6[1] = uVar2;
      }
      func_0x000180746604(plVar6 + 2,(undefined8 *)*plVar1 + 2,*(undefined8 *)*plVar1);
      lVar8 = *plVar1;
      *plVar1 = (longlong)plVar6;
      if (lVar8 != 0x180879250) {
        ___V_YAXPEAX_Z();
      }
    }
    memmove(*plVar1 + *(longlong *)*plVar1 + 0x10,&UNK_1807eca04,1);
    *(ulonglong *)*plVar1 = uVar3;
    *(undefined1 *)(*plVar1 + 0x10 + uVar3) = 0;
    FUN_1806ad0e0(param_3,0);
    param_3 = *(longlong *)(param_3 + 0x38);
  } while ((**(longlong **)(param_3 + 0x28) != 0) || (**(longlong **)(param_3 + 0x20) != 0));
  lVar8 = *(longlong *)*plVar1;
  uVar3 = ((longlong *)*plVar1)[1];
  if (*(longlong *)(param_2 + 0x28) == 0) {
    uVar7 = lVar8 + 3;
    if (uVar3 < uVar7) {
      FUN_1806ab9e0(plVar1,uVar3 + uVar7);
    }
    memmove(*plVar1 + *(longlong *)*plVar1 + 0x10,&UNK_1807eca08,3);
    *(ulonglong *)*plVar1 = uVar7;
    *(undefined1 *)(lVar8 + 0x13 + *plVar1) = 0;
    plVar6 = *(longlong **)(param_1 + 0x20);
    lVar8 = *plVar6;
    uVar7 = *(longlong *)*plVar1 + lVar8;
    uVar3 = ((longlong *)*plVar1)[1];
    if (uVar3 < uVar7) {
      FUN_1806ab9e0(plVar1,uVar3 + uVar7);
    }
    memmove(*plVar1 + *(longlong *)*plVar1 + 0x10,plVar6 + 2,lVar8);
    *(ulonglong *)*plVar1 = uVar7;
    *(undefined1 *)(*plVar1 + 0x10 + uVar7) = 0;
  }
  else {
    uVar7 = lVar8 + 1;
    if (uVar3 < uVar7) {
      FUN_1806ab9e0(plVar1,uVar3 + uVar7);
    }
    memmove(*plVar1 + *(longlong *)*plVar1 + 0x10,&UNK_1807ec9f8,1);
    *(ulonglong *)*plVar1 = uVar7;
    *(undefined1 *)(*plVar1 + 0x10 + uVar7) = 0;
    lVar8 = (**(code **)(**(longlong **)(param_2 + 0x28) + 0x60))();
    if (((lVar8 == 0) || (*(longlong **)(param_2 + 0x30) != *(longlong **)(param_2 + 0x28))) ||
       (lVar8 = (**(code **)(**(longlong **)(param_2 + 0x28) + 0x60))(),
       *(char *)(lVar8 + 0x50) != '\0')) {
      plVar6 = *(longlong **)(param_1 + 0x20);
      lVar8 = *plVar6;
      uVar7 = *(longlong *)*plVar1 + lVar8;
      uVar3 = ((longlong *)*plVar1)[1];
      if (uVar3 < uVar7) {
        FUN_1806ab9e0(plVar1,uVar3 + uVar7);
      }
      memmove(*plVar1 + *(longlong *)*plVar1 + 0x10,plVar6 + 2,lVar8);
      *(ulonglong *)*plVar1 = uVar7;
      *(undefined1 *)(uVar7 + 0x10 + *plVar1) = 0;
    }
    else {
      *(undefined1 *)(param_1 + 0xc) = 1;
    }
  }
  *(int *)(param_1 + 8) = *(int *)(param_1 + 8) + 1;
  return 1;
}

