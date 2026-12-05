
void FUN_1806eddc0(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  char cVar1;
  char cVar2;
  
  if (*(int *)(param_1 + 0x28) != -1) {
    cVar1 = FUN_1806ea900(param_1,param_2,param_4);
    cVar2 = FUN_1806ea900(param_1,param_3,param_4);
    if (cVar2 == '\0') {
      func_0x0001806e8690(param_1,param_2,param_4);
    }
    else {
      func_0x0001806ec240();
    }
    if (cVar1 == '\0') {
      func_0x0001806e8690(param_1,param_3,param_4);
    }
    else {
      func_0x0001806ec240();
    }
  }
  return;
}

