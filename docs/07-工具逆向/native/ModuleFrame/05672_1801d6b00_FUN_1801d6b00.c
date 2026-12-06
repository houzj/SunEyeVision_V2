
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801d6b00(longlong param_1,char *param_2)

{
  uint uVar1;
  char cVar2;
  longlong lVar3;
  undefined1 auStack_58 [32];
  undefined8 local_38;
  undefined1 local_30;
  undefined7 uStack_2f;
  undefined8 local_20;
  ulonglong local_18;
  ulonglong local_10;
  
  local_38 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_58;
  cVar2 = *(char *)(param_1 + 0x80);
  if ((((byte)(cVar2 - 0x30U) < 10) || ((byte)(cVar2 + 0x9fU) < 6)) || ((byte)(cVar2 + 0xbfU) < 6))
  {
    do {
      if (cVar2 == '\n') {
        *(int *)(param_1 + 0x9c) = *(int *)(param_1 + 0x9c) + 1;
        *(undefined4 *)(param_1 + 0xa0) = 0;
      }
      else if (cVar2 == '\t') {
        uVar1 = *(uint *)(param_1 + 0xa0) & 0x80000007;
        if ((int)uVar1 < 0) {
          uVar1 = (uVar1 - 1 | 0xfffffff8) + 1;
        }
        *(uint *)(param_1 + 0xa0) = (*(uint *)(param_1 + 0xa0) - uVar1) + 8;
      }
      else {
        *(int *)(param_1 + 0xa0) = *(int *)(param_1 + 0xa0) + 1;
      }
      *(int *)(param_1 + 0x94) = *(int *)(param_1 + 0x94) + 1;
      if (*(int *)(param_1 + 0x94) < *(int *)(param_1 + 0x90)) {
        *(undefined1 *)(param_1 + 0x80) =
             *(undefined1 *)((longlong)*(int *)(param_1 + 0x94) + *(longlong *)(param_1 + 0x88));
      }
      else {
        FUN_1801d8cb0(param_1);
      }
      cVar2 = *(char *)(param_1 + 0x80);
    } while ((((byte)(cVar2 - 0x30U) < 10) || ((byte)(cVar2 + 0x9fU) < 6)) ||
            ((byte)(cVar2 + 0xbfU) < 6));
  }
  else {
    local_18 = 0xf;
    lVar3 = 0;
    local_20 = 0;
    local_30 = 0;
    if (*param_2 != '\0') {
      lVar3 = -1;
      do {
        lVar3 = lVar3 + 1;
      } while (param_2[lVar3] != '\0');
    }
    FUN_180006300(&local_30,param_2,lVar3);
    (**(code **)(**(longlong **)(param_1 + 0x78) + 8))
              (*(longlong **)(param_1 + 0x78),*(undefined4 *)(param_1 + 0x9c),
               *(undefined4 *)(param_1 + 0xa0),&local_30);
    if (0xf < local_18) {
      operator_delete((void *)CONCAT71(uStack_2f,local_30));
    }
  }
  return;
}

