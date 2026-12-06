
longlong * FUN_1806aba90(longlong *param_1,undefined8 param_2,ulonglong param_3,undefined8 param_4)

{
  ulonglong uVar1;
  longlong lVar2;
  undefined1 auVar3 [16];
  undefined8 uVar4;
  ulonglong *puVar5;
  undefined8 uVar6;
  
  uVar6 = 0xfffffffffffffffe;
  uVar1 = *(ulonglong *)(*param_1 + 8);
  if ((uVar1 < param_3) || ((param_3 + 8) * 3 < uVar1)) {
    if (param_3 == 0) {
      puVar5 = (ulonglong *)0x180879250;
    }
    else {
      auVar3._8_8_ = 0;
      auVar3._0_8_ = param_3 + 0x1b >> 2;
      uVar4 = SUB168(ZEXT816(4) * auVar3,0);
      if (SUB168(ZEXT816(4) * auVar3,8) != 0) {
        uVar4 = 0xffffffffffffffff;
      }
      puVar5 = (ulonglong *)func_0x000180745af4(uVar4);
      *puVar5 = param_3;
      *(undefined1 *)((longlong)puVar5 + param_3 + 0x10) = 0;
      puVar5[1] = param_3;
    }
    func_0x000180746604(puVar5 + 2,param_2,param_3,param_4,uVar6);
    lVar2 = *param_1;
    *param_1 = (longlong)puVar5;
    if (lVar2 != 0x180879250) {
      ___V_YAXPEAX_Z();
    }
  }
  else {
    memmove(*param_1 + 0x10,param_2,param_3);
    *(ulonglong *)*param_1 = param_3;
    *(undefined1 *)(*param_1 + 0x10 + param_3) = 0;
  }
  return param_1;
}

