
int FUN_1805e65a0(undefined8 param_1,longlong param_2)

{
  int iVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  ulonglong in_stack_ffffffffffffffd0;
  int aiStack_28 [2];
  undefined8 uStack_20;
  undefined8 uStack_18;
  
  uStack_18 = 0xfffffffffffffffe;
  aiStack_28[0] = 0;
  uStack_20 = 0;
  if (param_2 == 0) {
    iVar3 = -0x1fffffff;
  }
  else {
    iVar3 = FUN_180677b60(param_2,aiStack_28,&uStack_20);
    iVar1 = aiStack_28[0];
    if (iVar3 == 0) {
      if (aiStack_28[0] == 0) {
        cVar2 = FUN_18057a5b0(2);
        if (cVar2 != '\0') {
          uVar4 = FUN_18057a310();
          FUN_18057a4b0(uVar4,2,&UNK_1807d9340,&UNK_1807d9308,0x180c);
        }
      }
      else {
        cVar2 = FUN_18057a5b0(4);
        if (cVar2 != '\0') {
          uVar4 = FUN_18057a310();
          FUN_18057a4b0(uVar4,4,&UNK_1807d9370,&UNK_1807d9308,0x1808,
                        in_stack_ffffffffffffffd0 & 0xffffffff00000000);
        }
      }
      if ((uRam0000000180879578 & 1) == 0) {
        uRam0000000180879578 = uRam0000000180879578 | 1;
        FUN_1805a6e80();
        FUN_180745c88(&UNK_18075e9f0);
      }
      (**(code **)(lRam0000000180879460 + 8))(0x180879460,iVar1,uStack_20);
      return 0;
    }
  }
  cVar2 = FUN_18057a5b0(4);
  if (cVar2 != '\0') {
    uVar4 = FUN_18057a310();
    FUN_18057a4b0(uVar4,4,&UNK_1807cc748,&UNK_1807d9308,0x1804,&UNK_1807d9250);
  }
  return iVar3;
}

