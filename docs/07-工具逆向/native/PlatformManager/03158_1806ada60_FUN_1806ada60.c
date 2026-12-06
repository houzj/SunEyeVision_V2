
longlong * FUN_1806ada60(longlong param_1,longlong param_2,undefined8 param_3,undefined8 param_4)

{
  longlong *plVar1;
  ulonglong *puVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  undefined1 auVar5 [16];
  undefined8 uVar6;
  ulonglong *puVar7;
  longlong lVar8;
  undefined8 uVar9;
  
  lVar8 = -1;
  do {
    lVar8 = lVar8 + 1;
  } while (*(char *)(*(longlong *)(param_1 + 0x38) + 0x10 + lVar8) != '\0');
  FUN_1806aba90(param_2 + 0x38);
  *(undefined8 *)(param_2 + 0x10) = *(undefined8 *)(param_1 + 0x10);
  *(undefined8 *)(param_2 + 8) = *(undefined8 *)(param_1 + 8);
  FUN_1806aba90(param_2 + 0x50,*(undefined8 **)(param_1 + 0x50) + 2,
                **(undefined8 **)(param_1 + 0x50));
  FUN_1806aba90(param_2 + 0x58,*(undefined8 **)(param_1 + 0x58) + 2,
                **(undefined8 **)(param_1 + 0x58));
  plVar1 = (longlong *)(param_2 + 0x60);
  puVar2 = *(ulonglong **)(param_1 + 0x60) + 2;
  uVar4 = **(ulonglong **)(param_1 + 0x60);
  uVar9 = 0xfffffffffffffffe;
  uVar3 = *(ulonglong *)(*plVar1 + 8);
  if ((uVar3 < uVar4) || ((uVar4 + 8) * 3 < uVar3)) {
    if (uVar4 == 0) {
      puVar7 = (ulonglong *)0x180879250;
    }
    else {
      auVar5._8_8_ = 0;
      auVar5._0_8_ = uVar4 + 0x1b >> 2;
      uVar6 = SUB168(ZEXT816(4) * auVar5,0);
      if (SUB168(ZEXT816(4) * auVar5,8) != 0) {
        uVar6 = 0xffffffffffffffff;
      }
      puVar7 = (ulonglong *)func_0x000180745af4(uVar6);
      *puVar7 = uVar4;
      *(undefined1 *)((longlong)puVar7 + uVar4 + 0x10) = 0;
      puVar7[1] = uVar4;
    }
    func_0x000180746604(puVar7 + 2,puVar2,uVar4,param_4,uVar9);
    lVar8 = *plVar1;
    *plVar1 = (longlong)puVar7;
    if (lVar8 != 0x180879250) {
      ___V_YAXPEAX_Z();
    }
  }
  else {
    memmove(*plVar1 + 0x10,puVar2,uVar4);
    *(ulonglong *)*plVar1 = uVar4;
    *(undefined1 *)(*plVar1 + 0x10 + uVar4) = 0;
  }
  return plVar1;
}

