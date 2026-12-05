
int FUN_1805e6460(undefined8 param_1,longlong param_2)

{
  int iVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  undefined8 in_stack_ffffffffffffffe0;
  undefined4 uVar5;
  int aiStack_18 [2];
  undefined8 uStack_10;
  
  uVar5 = (undefined4)((ulonglong)in_stack_ffffffffffffffe0 >> 0x20);
  uStack_10 = 0xfffffffffffffffe;
  aiStack_18[0] = 0;
  if (param_2 == 0) {
    iVar3 = -0x1fffffff;
  }
  else {
    iVar3 = FUN_180677870(param_2,aiStack_18);
    iVar1 = aiStack_18[0];
    if (iVar3 == 0) {
      if (aiStack_18[0] == 0) {
        cVar2 = FUN_18057a5b0(2);
        if (cVar2 != '\0') {
          uVar4 = FUN_18057a310();
          FUN_18057a4b0(uVar4,2,&UNK_1807d9278,&UNK_1807d92d0,0x17e5);
        }
      }
      else {
        cVar2 = FUN_18057a5b0(4);
        if (cVar2 != '\0') {
          uVar4 = FUN_18057a310();
          FUN_18057a4b0(uVar4,4,&UNK_1807d92a0,&UNK_1807d92d0,0x17e1,CONCAT44(uVar5,iVar1));
        }
      }
      if ((uRam0000000180879578 & 1) == 0) {
        uRam0000000180879578 = uRam0000000180879578 | 1;
        FUN_1805a6e80();
        FUN_180745c88(&UNK_18075e9f0);
      }
      (**(code **)(lRam0000000180879460 + 0x18))(0x180879460,iVar1);
      return 0;
    }
  }
  cVar2 = FUN_18057a5b0(4);
  if (cVar2 != '\0') {
    uVar4 = FUN_18057a310();
    FUN_18057a4b0(uVar4,4,&UNK_1807cc748,&UNK_1807d92d0,0x17dd,&UNK_1807d91a8);
  }
  return iVar3;
}

