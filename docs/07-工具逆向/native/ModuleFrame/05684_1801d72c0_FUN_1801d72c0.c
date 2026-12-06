
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801d72c0(longlong param_1,undefined8 *param_2)

{
  ulonglong uVar1;
  undefined4 uVar2;
  int iVar3;
  int iVar4;
  code *pcVar5;
  char cVar6;
  uint uVar7;
  undefined1 auStack_68 [32];
  undefined8 local_48;
  undefined1 local_40;
  undefined7 uStack_3f;
  undefined8 local_30;
  ulonglong local_28;
  ulonglong local_20;
  
  local_48 = 0xfffffffffffffffe;
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_68;
  uVar2 = *(undefined4 *)(param_1 + 0x9c);
  iVar3 = *(int *)(param_1 + 0xa0);
  if (param_2 != (undefined8 *)0x0) {
    *(undefined8 **)(param_1 + 0xa8) = param_2;
    *(undefined4 *)(param_1 + 0xb0) = *(undefined4 *)(param_1 + 0x94);
  }
LAB_1801d7317:
  do {
    while( true ) {
      cVar6 = *(char *)(param_1 + 0x80);
      while (((cVar6 != '\0' && (cVar6 = *(char *)(param_1 + 0x80), cVar6 != '*')) && (cVar6 != '/')
             )) {
        if (cVar6 == '\n') goto LAB_1801d73ab;
        if (cVar6 == '\t') {
          uVar7 = *(uint *)(param_1 + 0xa0) & 0x80000007;
          if ((int)uVar7 < 0) {
            uVar7 = (uVar7 - 1 | 0xfffffff8) + 1;
          }
          *(uint *)(param_1 + 0xa0) = (*(uint *)(param_1 + 0xa0) - uVar7) + 8;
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
        cVar6 = *(char *)(param_1 + 0x80);
      }
      cVar6 = *(char *)(param_1 + 0x80);
      if (cVar6 != '\n') break;
LAB_1801d73ab:
      *(int *)(param_1 + 0x9c) = *(int *)(param_1 + 0x9c) + 1;
      *(undefined4 *)(param_1 + 0xa0) = 0;
      *(int *)(param_1 + 0x94) = *(int *)(param_1 + 0x94) + 1;
      if (*(int *)(param_1 + 0x94) < *(int *)(param_1 + 0x90)) {
        *(undefined1 *)(param_1 + 0x80) =
             *(undefined1 *)((longlong)*(int *)(param_1 + 0x94) + *(longlong *)(param_1 + 0x88));
      }
      else {
        FUN_1801d8cb0(param_1);
      }
      if (param_2 != (undefined8 *)0x0) {
        iVar4 = *(int *)(param_1 + 0xb0);
        if (*(int *)(param_1 + 0x94) != iVar4) {
          FUN_18001f5e0(*(undefined8 *)(param_1 + 0xa8),
                        (longlong)iVar4 + *(longlong *)(param_1 + 0x88),
                        (longlong)(*(int *)(param_1 + 0x94) - iVar4));
        }
        *(undefined8 *)(param_1 + 0xa8) = 0;
        *(undefined4 *)(param_1 + 0xb0) = 0xffffffff;
      }
      FUN_1801d6f50(param_1);
      if ((*(char *)(param_1 + 0x80) == '*') &&
         (FUN_1801d85a0(param_1), *(char *)(param_1 + 0x80) == '/')) {
        FUN_1801d85a0(param_1);
        return;
      }
      if (param_2 != (undefined8 *)0x0) {
        *(undefined8 **)(param_1 + 0xa8) = param_2;
        *(undefined4 *)(param_1 + 0xb0) = *(undefined4 *)(param_1 + 0x94);
      }
    }
    if (cVar6 == '*') {
      FUN_1801d85a0(param_1);
      cVar6 = *(char *)(param_1 + 0x80);
      if (cVar6 == '/') {
        FUN_1801d85a0(param_1);
        if (param_2 == (undefined8 *)0x0) {
          return;
        }
        FUN_1801d8da0(param_1);
        uVar1 = param_2[2] - 2;
        if (uVar1 <= (ulonglong)param_2[2]) {
          param_2[2] = uVar1;
          if (0xf < (ulonglong)param_2[3]) {
            param_2 = (undefined8 *)*param_2;
          }
          *(undefined1 *)((longlong)param_2 + uVar1) = 0;
          return;
        }
        std::_Xout_of_range("invalid string position");
        pcVar5 = (code *)swi(3);
        (*pcVar5)();
        return;
      }
    }
    else if (cVar6 == '/') {
      FUN_1801d85a0(param_1);
      cVar6 = *(char *)(param_1 + 0x80);
      if (cVar6 == '*') {
        local_28 = 0xf;
        local_30 = 0;
        local_40 = 0;
        FUN_180006300(&local_40,"\"/*\" inside block comment.  Block comments cannot be nested.",
                      0x3c);
        (**(code **)(**(longlong **)(param_1 + 0x78) + 8))
                  (*(longlong **)(param_1 + 0x78),*(undefined4 *)(param_1 + 0x9c),
                   *(undefined4 *)(param_1 + 0xa0),&local_40);
        if (0xf < local_28) {
          operator_delete((void *)CONCAT71(uStack_3f,local_40));
        }
        goto LAB_1801d7317;
      }
    }
    if (cVar6 == '\0') {
      local_28 = 0xf;
      local_30 = 0;
      local_40 = 0;
      FUN_180006300(&local_40,"End-of-file inside block comment.",0x21);
      (**(code **)(**(longlong **)(param_1 + 0x78) + 8))
                (*(longlong **)(param_1 + 0x78),*(undefined4 *)(param_1 + 0x9c),
                 *(undefined4 *)(param_1 + 0xa0),&local_40);
      if (0xf < local_28) {
        operator_delete((void *)CONCAT71(uStack_3f,local_40));
      }
      local_28 = 0xf;
      local_30 = 0;
      local_40 = 0;
      FUN_180006300(&local_40,"  Comment started here.",0x17);
      (**(code **)(**(longlong **)(param_1 + 0x78) + 8))
                (*(longlong **)(param_1 + 0x78),uVar2,iVar3 + -2,&local_40);
      if (0xf < local_28) {
        operator_delete((void *)CONCAT71(uStack_3f,local_40));
      }
      if (param_2 != (undefined8 *)0x0) {
        FUN_1801d8da0(param_1);
      }
      return;
    }
  } while( true );
}

