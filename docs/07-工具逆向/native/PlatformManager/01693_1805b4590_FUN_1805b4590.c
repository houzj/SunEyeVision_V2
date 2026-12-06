
undefined8 FUN_1805b4590(longlong *param_1)

{
  longlong lVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  undefined8 uVar5;
  undefined *puVar6;
  undefined4 extraout_XMM0_Da;
  undefined4 uVar7;
  
  cVar2 = FUN_18057a5b0(2);
  uVar7 = extraout_XMM0_Da;
  if (cVar2 != '\0') {
    uVar4 = FUN_18057a310();
    uVar7 = FUN_18057a4b0(uVar4,2,&UNK_1807cf688,&UNK_1807cf6d8,0x62);
  }
  if (param_1 == (longlong *)0x0) {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar4 = FUN_18057a310();
      FUN_18057a4b0(uVar4,4,&UNK_1807cf6f0,&UNK_1807cf6d8,0x66);
    }
    return 0xe0000001;
  }
  lVar1 = *param_1;
  if (lVar1 == 0) {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar4 = FUN_18057a310();
      FUN_18057a4b0(uVar4,4,&UNK_1807cf648,&UNK_1807cf6d8,0x6c);
    }
    return 0xe0000001;
  }
  cVar2 = FUN_180595170(uVar7,param_1 + 1);
  if (cVar2 == '\0') {
    iVar3 = FUN_1805be950(lVar1,param_1 + 5);
  }
  else {
    iVar3 = FUN_1805bd070();
  }
  if (iVar3 == 0) {
    FUN_1805bd600(lVar1);
    cVar2 = FUN_18057a5b0(2);
    if (cVar2 == '\0') goto code_r0x0001805b4754;
    if ((uRam00000001808793b0 & 1) == 0) {
      uRam00000001808793b0 = uRam00000001808793b0 | 1;
      uRam0000000180879368 = 0;
      uRam00000001808793a0 = 0;
      uRam0000000180879360 = 1;
      uRam0000000180879370 = 0;
      uRam0000000180879378 = 0;
      uRam0000000180879380 = 0;
      uRam0000000180879388 = 0;
      uRam0000000180879390 = 0;
      uRam0000000180879398 = 0;
      FUN_180745c88(&UNK_18075e4e0);
    }
    uVar7 = 0x7e;
    puVar6 = &UNK_1807cf6b8;
    uVar5 = 2;
    uVar4 = 0x180879360;
  }
  else {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 == '\0') goto code_r0x0001805b4754;
    uVar4 = FUN_18057a310();
    uVar7 = 0x78;
    puVar6 = &UNK_1807cf698;
    uVar5 = 4;
  }
  FUN_18057a4b0(uVar4,uVar5,puVar6,&UNK_1807cf6d8,uVar7);
code_r0x0001805b4754:
  FUN_180596100(lVar1,0);
  cVar2 = FUN_18057a5b0(2);
  if (cVar2 != '\0') {
    uVar4 = FUN_18057a310();
    FUN_18057a4b0(uVar4,2,&UNK_1807cf660,&UNK_1807cf6d8,0x83);
  }
  return 0;
}

