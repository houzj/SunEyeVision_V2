
void FUN_1805a88c0(longlong param_1,undefined4 *param_2)

{
  longlong lVar1;
  longlong lVar2;
  code *pcVar3;
  char cVar4;
  undefined8 uVar5;
  longlong lVar6;
  longlong *plVar7;
  undefined8 uVar8;
  
  uVar8 = 0xfffffffffffffffe;
  cVar4 = FUN_18057a5b0(4);
  if (cVar4 != '\0') {
    plVar7 = (longlong *)(param_2 + 2);
    if (0xf < *(ulonglong *)(param_2 + 8)) {
      plVar7 = (longlong *)*plVar7;
    }
    uVar5 = FUN_18057a310();
    FUN_18057a4b0(uVar5,4,&UNK_1807ce3b0,&UNK_1807ce468,0x1dd,plVar7,*param_2,param_2[1],uVar8);
  }
  lVar1 = param_1 + 0x88;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  lVar2 = *(longlong *)(param_1 + 0xb0);
  lVar6 = FUN_1805a9d20();
  if (*(longlong *)(param_1 + 0xb8) == 0x492492492492491) {
    __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
    pcVar3 = (code *)swi(3);
    (*pcVar3)();
    return;
  }
  *(longlong *)(param_1 + 0xb8) = *(longlong *)(param_1 + 0xb8) + 1;
  *(longlong *)(lVar2 + 8) = lVar6;
  **(longlong **)(lVar6 + 8) = lVar6;
  if (lVar1 != 0) {
    LeaveCriticalSection(lVar1);
  }
  return;
}

