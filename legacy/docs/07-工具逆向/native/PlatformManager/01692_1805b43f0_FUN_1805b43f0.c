
undefined4 FUN_1805b43f0(longlong *param_1)

{
  longlong lVar1;
  char cVar2;
  undefined4 uVar3;
  undefined8 uVar4;
  
  if (param_1 == (longlong *)0x0) {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar4 = FUN_18057a310();
      FUN_18057a4b0(uVar4,4,&UNK_1807cf670,&UNK_1807cf630,0x46);
    }
    return 0xe0000001;
  }
  lVar1 = *param_1;
  cVar2 = FUN_18057a5b0(2);
  if (cVar2 != '\0') {
    uVar4 = FUN_18057a310();
    FUN_18057a4b0(uVar4,2,&UNK_1807cf688,&UNK_1807cf630,0x4c);
  }
  if (lVar1 == 0) {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar4 = FUN_18057a310();
      FUN_18057a4b0(uVar4,4,&UNK_1807cf648,&UNK_1807cf630,0x4f);
    }
    return 0xe0000001;
  }
  uVar3 = FUN_180595710(lVar1,param_1 + 1,param_1 + 5);
  cVar2 = FUN_18057a5b0(2);
  if (cVar2 != '\0') {
    uVar4 = FUN_18057a310();
    FUN_18057a4b0(uVar4,2,&UNK_1807cc3d8,&UNK_1807cc3f8,0x27f);
  }
  if (*(longlong *)(lVar1 + 0x140) != 0) {
    SetEvent();
  }
  *(undefined4 *)(lVar1 + 0x148) = uVar3;
  cVar2 = FUN_18057a5b0(2);
  if (cVar2 != '\0') {
    uVar4 = FUN_18057a310();
    FUN_18057a4b0(uVar4,2,&UNK_1807cf660,&UNK_1807cf630,0x5a);
  }
  return uVar3;
}

