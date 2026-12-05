
void FUN_1805a9660(longlong param_1)

{
  undefined1 uVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  undefined1 auStackX_10 [8];
  int aiStackX_18 [4];
  
  auStackX_10[0] = 0;
  aiStackX_18[0] = 5;
  iVar3 = FUN_1805cfab0(param_1,auStackX_10,aiStackX_18);
  if (iVar3 == 0) {
    iVar3 = aiStackX_18[0];
    if (aiStackX_18[0] < 1) {
      iVar3 = 1;
    }
    *(undefined1 *)(param_1 + 0xfa) = auStackX_10[0];
    *(int *)(param_1 + 0xfc) = iVar3;
    uVar4 = GetTickCount64();
    *(undefined1 *)(param_1 + 0x100) = 0;
    *(undefined8 *)(param_1 + 0x108) = uVar4;
    cVar2 = FUN_18057a5b0(2);
    if (cVar2 != '\0') {
      uVar1 = *(undefined1 *)(param_1 + 0xfa);
      uVar4 = FUN_18057a310();
      FUN_18057a4b0(uVar4,2,&UNK_1807ce640,&UNK_1807ce6b0,0x29f,uVar1,
                    *(undefined4 *)(param_1 + 0xfc));
    }
  }
  else {
    cVar2 = FUN_18057a5b0(3);
    if (cVar2 != '\0') {
      uVar4 = FUN_18057a310();
      FUN_18057a4b0(uVar4,3,&UNK_1807ce600,&UNK_1807ce6b0,0x294);
      return;
    }
  }
  return;
}

