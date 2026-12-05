
void FUN_1801cb400(void *param_1,longlong param_2,void *param_3,longlong param_4,longlong param_5,
                  undefined8 param_6)

{
  void *pvVar1;
  void *pvVar2;
  
  for (; param_4 * 2 <= param_5; param_5 = param_5 + param_4 * -2) {
    pvVar1 = (void *)((longlong)param_1 + param_4 * 8);
    pvVar2 = (void *)((longlong)pvVar1 + param_4 * 8);
    param_3 = (void *)FUN_1801cc980(param_1,pvVar1,pvVar1,pvVar2,param_3,param_6);
    param_1 = pvVar2;
  }
  if (param_5 <= param_4) {
    memmove(param_3,param_1,param_2 - (longlong)param_1 & 0xfffffffffffffff8);
    return;
  }
  pvVar1 = (void *)((longlong)param_1 + param_4 * 8);
  FUN_1801cc980(param_1,pvVar1,pvVar1,param_2,param_3,param_6);
  return;
}

