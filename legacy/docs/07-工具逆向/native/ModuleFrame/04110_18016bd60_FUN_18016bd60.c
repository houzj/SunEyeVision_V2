
void FUN_18016bd60(longlong *param_1,undefined8 param_2,int param_3,undefined8 param_4)

{
  longlong lVar1;
  
  lVar1 = FUN_1801ab400(param_2);
  (**(code **)(*param_1 + 0x90))
            (param_1,param_4,
             *(undefined8 *)(*(longlong *)(lVar1 + 0x10) + 8 + (longlong)param_3 * 8));
  return;
}

