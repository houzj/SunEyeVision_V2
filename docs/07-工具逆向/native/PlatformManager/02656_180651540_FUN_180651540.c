
undefined8 FUN_180651540(longlong *param_1,longlong param_2)

{
  char cVar1;
  undefined8 uVar2;
  
  (**(code **)(*param_1 + 0x58))();
  if ((((*(longlong *)(param_2 + 8) == 0) && (*(longlong *)(param_2 + 0x18) == 0)) &&
      (*(longlong *)(param_2 + 0x28) == 0)) && (*(longlong *)(param_2 + 0x38) == 0)) {
    cVar1 = FUN_18057a5b0(2);
    if (cVar1 != '\0') {
      uVar2 = FUN_18057a310();
      FUN_18057a4b0(uVar2,2,&UNK_1807e4d58,&UNK_1807e4d38,0x8c);
      return 0;
    }
  }
  else {
    FUN_180651750(param_1,param_2);
  }
  return 0;
}

