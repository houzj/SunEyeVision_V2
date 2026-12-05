
void FUN_1801ae240(longlong *param_1,longlong *param_2)

{
  longlong lVar1;
  undefined8 *_Memory;
  char cVar2;
  undefined8 uVar3;
  ulonglong uVar4;
  longlong lVar5;
  undefined4 local_28 [2];
  undefined8 local_20;
  
  local_20 = 0xfffffffffffffffe;
  local_28[0] = 0;
  cVar2 = FUN_1801ae840(param_2);
  uVar4 = param_2[2];
  lVar1 = *param_2;
  if (cVar2 == '\0') {
    _Memory = *(undefined8 **)(param_1[4] + uVar4 * 8);
    FUN_1801ade70(_Memory,local_28,param_2[3]);
    if (_Memory[1] == 0) {
      uVar4 = uVar4 & 0xfffffffffffffffe;
      lVar5 = param_1[5];
      FUN_1801add90(_Memory,local_28,*(undefined8 *)*_Memory,(undefined8 *)*_Memory);
      if (_Memory[2] == 0) {
        free((void *)*_Memory);
      }
      if (lVar5 == 0) {
        free(_Memory);
      }
      *(undefined8 *)(param_1[4] + 8 + uVar4 * 8) = 0;
      *(undefined8 *)(param_1[4] + uVar4 * 8) = 0;
    }
  }
  else {
    lVar5 = *(longlong *)(param_1[4] + uVar4 * 8);
    if (lVar5 == lVar1) {
      lVar5 = *(longlong *)(lVar5 + 0x18);
    }
    else {
      uVar3 = FUN_1801a9530(param_1,lVar1,*(undefined8 *)(lVar5 + 0x18));
      *(undefined8 *)(lVar5 + 0x18) = uVar3;
    }
    *(longlong *)(param_1[4] + uVar4 * 8) = lVar5;
  }
  FUN_1801a9470(param_1,lVar1);
  *param_1 = *param_1 + -1;
  if ((uVar4 == param_1[3]) && ((ulonglong)param_1[3] < (ulonglong)param_1[1])) {
    do {
      if (*(longlong *)(param_1[4] + param_1[3] * 8) != 0) {
        return;
      }
      uVar4 = param_1[3] + 1;
      param_1[3] = uVar4;
    } while (uVar4 < (ulonglong)param_1[1]);
  }
  return;
}

