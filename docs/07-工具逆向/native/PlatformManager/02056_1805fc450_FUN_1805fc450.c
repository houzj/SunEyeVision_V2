
void FUN_1805fc450(longlong param_1,longlong *param_2,undefined8 param_3)

{
  char *pcVar1;
  longlong lVar2;
  longlong lVar3;
  char cVar4;
  longlong *plVar5;
  
  plVar5 = (longlong *)*param_2;
  if (*plVar5 != plVar5[2]) {
    *plVar5 = *plVar5 + 1;
  }
  plVar5 = (longlong *)*param_2;
  pcVar1 = (char *)*plVar5;
  if ((pcVar1 != (char *)plVar5[2]) && (*pcVar1 == 'u')) {
    if (pcVar1 != (char *)plVar5[2]) {
      *plVar5 = (longlong)(pcVar1 + 1);
    }
    plVar5 = (longlong *)*param_2;
    pcVar1 = (char *)*plVar5;
    if ((pcVar1 != (char *)plVar5[2]) && (*pcVar1 == 'l')) {
      if (pcVar1 != (char *)plVar5[2]) {
        *plVar5 = (longlong)(pcVar1 + 1);
      }
      plVar5 = (longlong *)*param_2;
      pcVar1 = (char *)*plVar5;
      if ((pcVar1 != (char *)plVar5[2]) && (*pcVar1 == 'l')) {
        if (pcVar1 != (char *)plVar5[2]) {
          *plVar5 = (longlong)(pcVar1 + 1);
        }
        cVar4 = FUN_1805fd6d0(param_3);
        if (cVar4 != '\0') {
          return;
        }
        lVar2 = *(longlong *)*param_2;
        lVar3 = ((longlong *)*param_2)[1];
        *(undefined4 *)(param_1 + 0x30) = 0x10;
        *(longlong *)(param_1 + 0x38) = lVar2 - lVar3;
        return;
      }
    }
  }
  lVar2 = *plVar5;
  lVar3 = plVar5[1];
  *(undefined4 *)(param_1 + 0x30) = 3;
  *(longlong *)(param_1 + 0x38) = lVar2 - lVar3;
  return;
}

