
void FUN_18019c5f0(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  char cVar1;
  char cVar2;
  
  if (*(int *)(param_1 + 0x28) != -1) {
    cVar1 = FUN_180199130(param_1,param_2,param_4);
    cVar2 = FUN_180199130(param_1,param_3,param_4);
    if (cVar2 == '\0') {
      FUN_180196ec0(param_1,param_2,param_4);
    }
    else {
      FUN_18019aa70();
    }
    if (cVar1 == '\0') {
      FUN_180196ec0(param_1,param_3,param_4);
    }
    else {
      FUN_18019aa70();
    }
  }
  return;
}

