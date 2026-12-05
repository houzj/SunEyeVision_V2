
longlong *
FUN_180090780(longlong param_1,longlong *param_2,longlong param_3,int param_4,uint param_5)

{
  ulonglong *puVar1;
  ulonglong uVar2;
  longlong lVar3;
  longlong lVar4;
  int iVar5;
  
  puVar1 = *(ulonglong **)(param_1 + 0x40);
  uVar2 = *puVar1;
  if ((uVar2 != 0) && (*(ulonglong *)(param_1 + 0x68) < uVar2)) {
    *(ulonglong *)(param_1 + 0x68) = uVar2;
  }
  if ((param_5 & 1) == 0) {
LAB_18009086e:
    if (((param_5 & 2) == 0) || (*puVar1 == 0)) {
      if (param_3 != 0) {
        param_3 = *(longlong *)_BADOFF_exref;
      }
      goto LAB_1800908f4;
    }
    if (param_4 == 2) {
      param_3 = param_3 + (*(longlong *)(param_1 + 0x68) - **(longlong **)(param_1 + 0x18));
    }
    else if (param_4 == 1) {
      param_3 = param_3 + (*puVar1 - **(longlong **)(param_1 + 0x18));
    }
    else if (param_4 != 0) {
      param_3 = *(longlong *)_BADOFF_exref;
    }
    if ((-1 < param_3) &&
       (param_3 <= *(longlong *)(param_1 + 0x68) - **(longlong **)(param_1 + 0x18))) {
      iVar5 = ((int)**(longlong **)(param_1 + 0x18) - (int)*puVar1) + (int)param_3;
      **(int **)(param_1 + 0x58) = **(int **)(param_1 + 0x58) - iVar5;
      **(longlong **)(param_1 + 0x40) = **(longlong **)(param_1 + 0x40) + (longlong)iVar5;
      goto LAB_1800908f4;
    }
  }
  else {
    lVar3 = **(longlong **)(param_1 + 0x38);
    if (lVar3 == 0) goto LAB_18009086e;
    if (param_4 == 2) {
      param_3 = param_3 + (*(longlong *)(param_1 + 0x68) - **(longlong **)(param_1 + 0x18));
    }
    else if (param_4 == 1) {
      if ((param_5 & 2) == 0) {
        param_3 = param_3 + (lVar3 - **(longlong **)(param_1 + 0x18));
      }
      else {
LAB_1800907fd:
        param_3 = *(longlong *)_BADOFF_exref;
      }
    }
    else if (param_4 != 0) goto LAB_1800907fd;
    if ((-1 < param_3) &&
       (param_3 <= *(longlong *)(param_1 + 0x68) - **(longlong **)(param_1 + 0x18))) {
      iVar5 = ((int)**(longlong **)(param_1 + 0x18) - (int)**(longlong **)(param_1 + 0x38)) +
              (int)param_3;
      **(int **)(param_1 + 0x50) = **(int **)(param_1 + 0x50) - iVar5;
      **(longlong **)(param_1 + 0x38) = **(longlong **)(param_1 + 0x38) + (longlong)iVar5;
      if ((param_5 & 2) != 0) {
        lVar3 = **(longlong **)(param_1 + 0x40);
        if (lVar3 != 0) {
          iVar5 = **(int **)(param_1 + 0x58);
          lVar4 = **(longlong **)(param_1 + 0x38);
          **(longlong **)(param_1 + 0x40) = lVar4;
          **(int **)(param_1 + 0x58) = (iVar5 + (int)lVar3) - (int)lVar4;
        }
      }
      goto LAB_1800908f4;
    }
  }
  param_3 = *(longlong *)_BADOFF_exref;
LAB_1800908f4:
  param_2[1] = 0;
  *(undefined4 *)(param_2 + 2) = 0;
  *param_2 = param_3;
  return param_2;
}

