
void FUN_180169f90(longlong *param_1,undefined8 param_2,int param_3,undefined8 param_4)

{
  longlong lVar1;
  undefined4 uVar2;
  
  uVar2 = 0;
  lVar1 = FUN_1801aa320(param_2);
  (**(code **)(*param_1 + 0x98))
            (param_1,*(undefined8 *)(*(longlong *)(lVar1 + 0x10) + 8 + (longlong)param_3 * 8),
             param_4,*param_1,uVar2);
  return;
}

