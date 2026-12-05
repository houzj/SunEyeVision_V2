
int FUN_18069ef40(longlong *param_1,undefined4 param_2,undefined8 param_3)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  
  iVar2 = (**(code **)(*param_1 + 8))();
  if (iVar2 - 3U < 6) {
    FUN_18069e3d0();
    FUN_18069e570();
  }
  else {
    iVar2 = FUN_18069c7c0(param_1,param_2,param_3);
    if (iVar2 != 0) {
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 != '\0') {
        uVar3 = FUN_18057a310();
        FUN_18057a4b0(uVar3,4,&UNK_1807ea330,&UNK_1807ea728,0xef);
      }
      return iVar2;
    }
  }
  return 0;
}

