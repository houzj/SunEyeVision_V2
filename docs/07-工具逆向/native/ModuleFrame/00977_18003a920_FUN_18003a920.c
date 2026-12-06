
void FUN_18003a920(ulonglong *param_1,ulonglong *param_2)

{
  ulonglong uVar1;
  ulonglong uVar2;
  ulonglong *puVar3;
  longlong lVar4;
  ulonglong *puVar5;
  
  if ((param_1 != param_2) && (puVar5 = param_1 + 1, puVar5 != param_2)) {
    do {
      uVar1 = *puVar5;
      if (*param_1 < uVar1) {
        lVar4 = (longlong)puVar5 - (longlong)param_1 >> 3;
        memmove(puVar5 + (1 - lVar4),param_1,lVar4 * 8);
        *param_1 = uVar1;
      }
      else {
        uVar2 = puVar5[-1];
        puVar3 = puVar5;
        while (uVar2 < uVar1) {
          *puVar3 = uVar2;
          uVar2 = puVar3[-2];
          puVar3 = puVar3 + -1;
        }
        *puVar3 = uVar1;
      }
      puVar5 = puVar5 + 1;
    } while (puVar5 != param_2);
  }
  return;
}

