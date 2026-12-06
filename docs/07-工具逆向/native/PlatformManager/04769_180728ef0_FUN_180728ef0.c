
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180728ef0(longlong param_1,undefined8 *param_2)

{
  ulonglong uVar1;
  undefined4 uVar2;
  int iVar3;
  int iVar4;
  code *pcVar5;
  char cVar6;
  uint uVar7;
  undefined1 auStack_68 [32];
  undefined8 uStack_48;
  undefined1 uStack_40;
  undefined7 uStack_3f;
  undefined8 uStack_30;
  ulonglong uStack_28;
  ulonglong uStack_20;
  
  uStack_48 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_68;
  uVar2 = *(undefined4 *)(param_1 + 0x9c);
  iVar3 = *(int *)(param_1 + 0xa0);
  if (param_2 != (undefined8 *)0x0) {
    *(undefined8 **)(param_1 + 0xa8) = param_2;
    *(undefined4 *)(param_1 + 0xb0) = *(undefined4 *)(param_1 + 0x94);
  }
code_r0x000180728f47:
  do {
    while( true ) {
      cVar6 = *(char *)(param_1 + 0x80);
      while (((cVar6 != '\0' && (cVar6 = *(char *)(param_1 + 0x80), cVar6 != '*')) && (cVar6 != '/')
             )) {
        if (cVar6 == '\n') goto code_r0x000180728fdb;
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
          FUN_18072a8e0(param_1);
        }
        cVar6 = *(char *)(param_1 + 0x80);
      }
      cVar6 = *(char *)(param_1 + 0x80);
      if (cVar6 != '\n') break;
code_r0x000180728fdb:
      *(int *)(param_1 + 0x9c) = *(int *)(param_1 + 0x9c) + 1;
      *(undefined4 *)(param_1 + 0xa0) = 0;
      *(int *)(param_1 + 0x94) = *(int *)(param_1 + 0x94) + 1;
      if (*(int *)(param_1 + 0x94) < *(int *)(param_1 + 0x90)) {
        *(undefined1 *)(param_1 + 0x80) =
             *(undefined1 *)((longlong)*(int *)(param_1 + 0x94) + *(longlong *)(param_1 + 0x88));
      }
      else {
        FUN_18072a8e0(param_1);
      }
      if (param_2 != (undefined8 *)0x0) {
        iVar4 = *(int *)(param_1 + 0xb0);
        if (*(int *)(param_1 + 0x94) != iVar4) {
          FUN_180581e20(*(undefined8 *)(param_1 + 0xa8),
                        (longlong)iVar4 + *(longlong *)(param_1 + 0x88),
                        (longlong)(*(int *)(param_1 + 0x94) - iVar4));
        }
        *(undefined8 *)(param_1 + 0xa8) = 0;
        *(undefined4 *)(param_1 + 0xb0) = 0xffffffff;
      }
      FUN_180728b80(param_1);
      if ((*(char *)(param_1 + 0x80) == '*') &&
         (func_0x00018072a1d0(param_1), *(char *)(param_1 + 0x80) == '/')) {
        func_0x00018072a1d0(param_1);
        goto code_r0x000180729256;
      }
      if (param_2 != (undefined8 *)0x0) {
        *(undefined8 **)(param_1 + 0xa8) = param_2;
        *(undefined4 *)(param_1 + 0xb0) = *(undefined4 *)(param_1 + 0x94);
      }
    }
    if (cVar6 == '*') {
      func_0x00018072a1d0(param_1);
      cVar6 = *(char *)(param_1 + 0x80);
      if (cVar6 == '/') {
        func_0x00018072a1d0(param_1);
        if (param_2 != (undefined8 *)0x0) {
          FUN_18072a9d0(param_1);
          uVar1 = param_2[2] - 2;
          if ((ulonglong)param_2[2] < uVar1) {
            __Xout_of_range_std__YAXPEBD_Z(&UNK_1807c5858);
            pcVar5 = (code *)swi(3);
            (*pcVar5)();
            return;
          }
          param_2[2] = uVar1;
          if (0xf < (ulonglong)param_2[3]) {
            param_2 = (undefined8 *)*param_2;
          }
          *(undefined1 *)((longlong)param_2 + uVar1) = 0;
        }
        goto code_r0x000180729256;
      }
      goto code_r0x00018072913b;
    }
    if (cVar6 == '/') {
      func_0x00018072a1d0(param_1);
      cVar6 = *(char *)(param_1 + 0x80);
      if (cVar6 == '*') {
        uStack_28 = 0xf;
        uStack_30 = 0;
        uStack_40 = 0;
        FUN_180577de0(&uStack_40,&UNK_180770ec8,0x3c);
        (**(code **)(**(longlong **)(param_1 + 0x78) + 8))
                  (*(longlong **)(param_1 + 0x78),*(undefined4 *)(param_1 + 0x9c),
                   *(undefined4 *)(param_1 + 0xa0),&uStack_40);
        if (0xf < uStack_28) {
          func_0x000180745cac(CONCAT71(uStack_3f,uStack_40));
        }
        goto code_r0x000180728f47;
      }
    }
code_r0x00018072913b:
    if (cVar6 == '\0') {
      uStack_28 = 0xf;
      uStack_30 = 0;
      uStack_40 = 0;
      FUN_180577de0(&uStack_40,&UNK_180770f08,0x21);
      (**(code **)(**(longlong **)(param_1 + 0x78) + 8))
                (*(longlong **)(param_1 + 0x78),*(undefined4 *)(param_1 + 0x9c),
                 *(undefined4 *)(param_1 + 0xa0),&uStack_40);
      if (0xf < uStack_28) {
        func_0x000180745cac(CONCAT71(uStack_3f,uStack_40));
      }
      uStack_28 = 0xf;
      uStack_30 = 0;
      uStack_40 = 0;
      FUN_180577de0(&uStack_40,&UNK_180770f30,0x17);
      (**(code **)(**(longlong **)(param_1 + 0x78) + 8))
                (*(longlong **)(param_1 + 0x78),uVar2,iVar3 + -2,&uStack_40);
      if (0xf < uStack_28) {
        func_0x000180745cac(CONCAT71(uStack_3f,uStack_40));
      }
      if (param_2 != (undefined8 *)0x0) {
        FUN_18072a9d0(param_1);
      }
code_r0x000180729256:
      FUN_180745b60(uStack_20 ^ (ulonglong)auStack_68);
      return;
    }
  } while( true );
}

