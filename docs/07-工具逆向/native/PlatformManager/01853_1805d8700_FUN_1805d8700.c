
undefined4 FUN_1805d8700(undefined8 param_1,longlong param_2)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined8 uVar4;
  
  if (*(longlong *)(param_2 + 8) == 0) {
    return 0;
  }
  cVar1 = FUN_18057a5b0(0);
  if (cVar1 != '\0') {
    uVar3 = FUN_18057a310();
    FUN_18057a4b0(uVar3,0,&UNK_1807d6440,&UNK_1807d6470,0x664);
  }
  uVar2 = FUN_1805e8db0(param_1,param_2);
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar3 = *(undefined8 *)(param_2 + 8);
    uVar4 = FUN_18057a310();
    FUN_18057a4b0(uVar4,2,&UNK_1807d6400,&UNK_1807d6470,0x689,uVar3,uVar2);
  }
  return uVar2;
}

