
int FUN_180628a30(undefined8 param_1,undefined8 param_2,longlong param_3,longlong param_4,
                 longlong *param_5)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  longlong lVar4;
  undefined8 in_stack_ffffffffffffffe0;
  undefined4 uVar6;
  undefined8 uVar5;
  undefined8 uVar7;
  
  uVar6 = (undefined4)((ulonglong)in_stack_ffffffffffffffe0 >> 0x20);
  uVar7 = 0xfffffffffffffffe;
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar3 = FUN_18057a310();
    uVar5 = param_2;
    FUN_18057a4b0(uVar3,2,&UNK_1807e14c0,&UNK_1807e14f8,0x15c9,param_2,uVar7);
    uVar6 = (undefined4)((ulonglong)uVar5 >> 0x20);
  }
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  iVar2 = FUN_1805e8280(0x180879580,param_2);
  if (iVar2 == 0) {
    _snprintf(param_3,param_4 + -1,&UNK_1807d7774);
  }
  else {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar7 = FUN_18057a310();
      uVar5 = CONCAT44(uVar6,iVar2);
      FUN_18057a4b0(uVar7,4,&UNK_1807e1488,&UNK_1807e14f8,0x15d0,uVar5);
      uVar6 = (undefined4)((ulonglong)uVar5 >> 0x20);
    }
    _snprintf(param_3,param_4 + -1,&UNK_1807d7c04,iVar2);
  }
  lVar4 = -1;
  do {
    lVar4 = lVar4 + 1;
  } while (*(char *)(param_3 + lVar4) != '\0');
  *param_5 = lVar4;
  cVar1 = FUN_18057a5b0(1);
  if (cVar1 != '\0') {
    uVar7 = FUN_18057a310();
    FUN_18057a4b0(uVar7,1,&UNK_1807e1450,&UNK_1807e14f8,0x15d5,CONCAT44(uVar6,iVar2));
  }
  return iVar2;
}

