
void FUN_1801cb4d0(longlong param_1,undefined8 param_2,undefined8 *param_3,longlong param_4,
                  longlong param_5,undefined8 param_6)

{
  longlong lVar1;
  longlong lVar2;
  undefined8 local_70;
  undefined8 uStack_68;
  undefined8 local_60;
  undefined8 uStack_58;
  undefined8 local_50;
  void *local_48 [6];
  
  for (; param_4 * 2 <= param_5; param_5 = param_5 + param_4 * -2) {
    lVar2 = param_1 + param_4 * 8;
    lVar1 = lVar2 + param_4 * 8;
    local_70 = 0;
    uStack_68 = 0;
    local_60 = 0;
    uStack_58 = 0;
    local_50 = param_3[4];
    lVar2 = FUN_1801cca70(local_48,param_1,lVar2,lVar2,lVar1,&local_70,param_6);
    param_3[4] = *(undefined8 *)(lVar2 + 0x20);
    if (local_48[0] != (void *)0x0) {
      operator_delete(local_48[0]);
    }
    param_1 = lVar1;
  }
  local_50 = param_3[4];
  local_70 = 0;
  uStack_68 = 0;
  local_60 = 0;
  uStack_58 = 0;
  if (param_4 < param_5) {
    lVar2 = param_1 + param_4 * 8;
    FUN_1801cca70(local_48,param_1,lVar2,lVar2,param_2,&local_70,param_6);
  }
  else {
    FUN_1801ccd50(local_48,param_1,param_2,&local_70);
  }
  if (local_48[0] != (void *)0x0) {
    operator_delete(local_48[0]);
  }
  if ((void *)*param_3 != (void *)0x0) {
    operator_delete((void *)*param_3);
  }
  return;
}

