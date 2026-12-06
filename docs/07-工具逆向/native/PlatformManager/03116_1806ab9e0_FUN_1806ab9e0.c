
void FUN_1806ab9e0(longlong *param_1,ulonglong param_2,undefined8 param_3,undefined8 param_4)

{
  longlong lVar1;
  undefined1 auVar2 [16];
  undefined8 uVar3;
  longlong *plVar4;
  undefined8 uVar5;
  
  uVar5 = 0xfffffffffffffffe;
  if ((ulonglong)((longlong *)*param_1)[1] < param_2) {
    lVar1 = *(longlong *)*param_1;
    if (param_2 == 0) {
      plVar4 = (longlong *)0x180879250;
    }
    else {
      auVar2._8_8_ = 0;
      auVar2._0_8_ = param_2 + 0x1b >> 2;
      uVar3 = SUB168(ZEXT816(4) * auVar2,0);
      if (SUB168(ZEXT816(4) * auVar2,8) != 0) {
        uVar3 = 0xffffffffffffffff;
      }
      plVar4 = (longlong *)func_0x000180745af4(uVar3);
      *plVar4 = lVar1;
      *(undefined1 *)((longlong)plVar4 + lVar1 + 0x10) = 0;
      plVar4[1] = param_2;
    }
    func_0x000180746604(plVar4 + 2,(undefined8 *)*param_1 + 2,*(undefined8 *)*param_1,param_4,uVar5)
    ;
    lVar1 = *param_1;
    *param_1 = (longlong)plVar4;
    if (lVar1 != 0x180879250) {
      ___V_YAXPEAX_Z();
    }
  }
  return;
}

