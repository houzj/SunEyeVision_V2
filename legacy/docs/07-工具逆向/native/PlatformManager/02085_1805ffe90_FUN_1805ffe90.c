
int FUN_1805ffe90(undefined8 param_1,longlong *param_2)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  longlong *plVar4;
  ulonglong uStackX_10;
  undefined8 in_stack_ffffffffffffffe8;
  undefined4 uVar6;
  undefined8 uVar5;
  ulonglong *puVar7;
  undefined4 uVar8;
  
  uVar6 = (undefined4)((ulonglong)in_stack_ffffffffffffffe8 >> 0x20);
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar3 = FUN_18057a310();
    FUN_18057a4b0(uVar3,2,&UNK_1807cf688,&UNK_1807dd780,CONCAT44(uVar6,0x498));
  }
  plVar4 = param_2;
  if (0xf < (ulonglong)param_2[3]) {
    plVar4 = (longlong *)*param_2;
  }
  puVar7 = &uStackX_10;
  uStackX_10 = 0;
  iVar2 = FUN_180600c50(param_1,0xfa5,0,0,plVar4,puVar7);
  uVar6 = (undefined4)((ulonglong)plVar4 >> 0x20);
  uVar8 = (undefined4)((ulonglong)puVar7 >> 0x20);
  if (iVar2 == -0x1fffffee) {
    if ((ulonglong)param_2[2] < uStackX_10) {
      FUN_180581f70(param_2,uStackX_10 - param_2[2],0);
    }
    else {
      param_2[2] = uStackX_10;
      if ((ulonglong)param_2[3] < 0x10) {
        *(undefined1 *)((longlong)param_2 + uStackX_10) = 0;
      }
      else {
        *(undefined1 *)(*param_2 + uStackX_10) = 0;
      }
    }
    if (0xf < (ulonglong)param_2[3]) {
      param_2 = (longlong *)*param_2;
    }
    puVar7 = &uStackX_10;
    iVar2 = FUN_180600c50(param_1,0xfa5,0,0,param_2,puVar7);
    uVar6 = (undefined4)((ulonglong)param_2 >> 0x20);
    uVar8 = (undefined4)((ulonglong)puVar7 >> 0x20);
  }
  if ((iVar2 != 0) && (cVar1 = FUN_18057a5b0(4), cVar1 != '\0')) {
    uVar3 = FUN_18057a310();
    uVar5 = CONCAT44(uVar6,0x4a6);
    FUN_18057a4b0(uVar3,4,&UNK_1807dd760,&UNK_1807dd780,uVar5,CONCAT44(uVar8,iVar2));
    uVar6 = (undefined4)((ulonglong)uVar5 >> 0x20);
  }
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar3 = FUN_18057a310();
    FUN_18057a4b0(uVar3,2,&UNK_1807cf660,&UNK_1807dd780,CONCAT44(uVar6,0x4a8));
  }
  return iVar2;
}

