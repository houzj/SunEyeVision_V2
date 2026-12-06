
void FUN_18011bd40(undefined8 param_1,undefined8 *param_2,undefined8 *param_3)

{
  longlong lVar1;
  undefined1 local_18 [16];
  
  for (; param_2 != param_3; param_2 = (undefined8 *)*param_2) {
    lVar1 = FUN_180073700(param_1,param_2 + 2);
    FUN_180073730(param_1,local_18,0,lVar1 + 0x1c,lVar1);
  }
  return;
}

