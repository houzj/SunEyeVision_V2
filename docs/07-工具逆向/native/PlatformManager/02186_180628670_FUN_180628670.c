
int FUN_180628670(undefined8 param_1,longlong param_2,longlong *param_3,longlong param_4,
                 longlong param_5,longlong *param_6)

{
  longlong lVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  longlong lVar5;
  longlong lVar6;
  longlong in_stack_ffffffffffffffe0;
  undefined4 uVar7;
  undefined8 uVar8;
  
  uVar8 = 0xfffffffffffffffe;
  cVar2 = FUN_18057a5b0(2);
  if (cVar2 != '\0') {
    uVar4 = FUN_18057a310();
    in_stack_ffffffffffffffe0 = param_2;
    FUN_18057a4b0(uVar4,2,&UNK_1807e1378,&UNK_1807e12b8,0x1590,param_2,uVar8);
  }
  lVar1 = *(longlong *)(*param_3 + 0x10);
  lVar5 = -1;
  lVar6 = -1;
  do {
    lVar6 = lVar6 + 1;
  } while (*(char *)(lVar6 + param_2) != '\0');
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  iVar3 = FUN_1805e7de0(0x180879580,param_2 + 1 + lVar1,(lVar6 - lVar1) + -1);
  if (iVar3 == 0) {
    _snprintf(param_4,param_5 + -1,&UNK_1807d7774);
  }
  else {
    cVar2 = FUN_18057a5b0(4);
    uVar7 = (undefined4)((ulonglong)in_stack_ffffffffffffffe0 >> 0x20);
    if (cVar2 != '\0') {
      uVar8 = FUN_18057a310();
      in_stack_ffffffffffffffe0 = CONCAT44(uVar7,iVar3);
      FUN_18057a4b0(uVar8,4,&UNK_1807e1340,&UNK_1807e12b8,0x159b,in_stack_ffffffffffffffe0);
    }
    _snprintf(param_4,param_5 + -1,&UNK_1807d7c04,iVar3);
  }
  do {
    uVar7 = (undefined4)((ulonglong)in_stack_ffffffffffffffe0 >> 0x20);
    lVar5 = lVar5 + 1;
  } while (*(char *)(param_4 + lVar5) != '\0');
  *param_6 = lVar5;
  cVar2 = FUN_18057a5b0(1);
  if (cVar2 != '\0') {
    uVar8 = FUN_18057a310();
    FUN_18057a4b0(uVar8,1,&UNK_1807e1308,&UNK_1807e12b8,0x15a0,CONCAT44(uVar7,iVar3));
  }
  return iVar3;
}

