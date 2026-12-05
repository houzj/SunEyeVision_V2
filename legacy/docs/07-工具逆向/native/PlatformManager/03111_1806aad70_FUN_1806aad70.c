
int FUN_1806aad70(longlong param_1,longlong param_2,longlong param_3,ulonglong param_4)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  ulonglong uVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  
  if (((param_2 == 0) || (param_3 == 0)) || (param_4 == 0)) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_18057a310();
      FUN_18057a4b0(uVar3,4,&UNK_1807cae80,&UNK_1807ec308,0x14a);
    }
    return -0x1fffffff;
  }
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar3 = FUN_18057a310();
    FUN_18057a4b0(uVar3,2,&UNK_1807ec328,&UNK_1807ec308,0x14d,param_2,param_4);
  }
  iVar2 = FUN_1806aa540(param_1,param_2,param_4);
  if (iVar2 == 0) {
    uVar5 = *(ulonglong *)(param_1 + 0x30);
    uVar4 = param_4 / uVar5;
    uVar6 = 0;
    uVar7 = uVar6;
    if (uVar4 != 0) {
      do {
        iVar2 = FUN_1806aa8f0(param_1,uVar7 + param_3,uVar5);
        if (iVar2 != 0) {
          cVar1 = FUN_18057a5b0(4);
          if (cVar1 != '\0') {
            uVar3 = FUN_18057a310();
            FUN_18057a4b0(uVar3,4,&UNK_1807cc748,&UNK_1807ec308,0x15d,&UNK_1807ec508);
          }
          goto code_r0x0001806aaf3a;
        }
        uVar5 = *(ulonglong *)(param_1 + 0x30);
        uVar6 = uVar6 + 1;
        uVar7 = uVar6 * uVar5;
      } while (uVar6 < uVar4);
    }
    if ((param_4 == uVar7) || (iVar2 = FUN_1806aa8f0(param_1,uVar7 + param_3), iVar2 == 0)) {
      *(ulonglong *)(param_1 + 0x38) = param_4;
    }
    else {
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 != '\0') {
        uVar3 = FUN_18057a310();
        FUN_18057a4b0(uVar3,4,&UNK_1807cc748,&UNK_1807ec308,0x169,&UNK_1807ec4a8);
      }
    }
  }
  else {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_18057a310();
      FUN_18057a4b0(uVar3,4,&UNK_1807ec4e8,&UNK_1807ec308,0x154);
    }
  }
  if (iVar2 != 0) {
code_r0x0001806aaf3a:
    FUN_1806aa780(param_1);
  }
  return iVar2;
}

