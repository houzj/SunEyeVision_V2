
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18017cd20(longlong *param_1,longlong param_2)

{
  undefined4 uVar1;
  longlong lVar2;
  longlong lVar3;
  undefined8 uVar4;
  undefined1 auStack_78 [32];
  void *local_58;
  undefined8 local_50;
  void *local_48 [3];
  ulonglong local_30;
  ulonglong local_28;
  
  local_50 = 0xfffffffffffffffe;
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  lVar2 = *param_1;
  *(uint *)(param_2 + 0x10) = *(uint *)(param_2 + 0x10) | 1;
  lVar3 = *(longlong *)(param_2 + 0x18);
  if (lVar3 == DAT_1802b15e8) {
    FUN_180001ac0(param_2 + 0x18);
  }
  else if (lVar3 != lVar2) {
    FUN_180006470(lVar3,lVar2,0,0xffffffffffffffff);
  }
  lVar2 = param_1[7];
  *(uint *)(param_2 + 0x10) = *(uint *)(param_2 + 0x10) | 2;
  *(int *)(param_2 + 0x20) = (int)lVar2;
  if ((char)param_1[4] != '\0') {
    lVar2 = param_1[5];
    *(uint *)(param_2 + 0x10) = *(uint *)(param_2 + 0x10) | 0x100;
    lVar3 = *(longlong *)(param_2 + 0x48);
    if (lVar3 == DAT_1802b15e8) {
      FUN_180001ac0(param_2 + 0x48);
    }
    else if (lVar3 != lVar2) {
      FUN_180006470(lVar3,lVar2,0,0xffffffffffffffff);
    }
  }
  lVar2 = param_1[8];
  *(uint *)(param_2 + 0x10) = *(uint *)(param_2 + 0x10) | 4;
  *(int *)(param_2 + 0x24) = (int)lVar2;
  uVar1 = *(undefined4 *)((longlong)param_1 + 0x3c);
  *(uint *)(param_2 + 0x10) = *(uint *)(param_2 + 0x10) | 8;
  *(undefined4 *)(param_2 + 0x38) = uVar1;
  if (*(char *)((longlong)param_1 + 0x44) != '\0') {
    if (*(char *)(param_1[10] + 0x29) == '\0') {
      FUN_180193730(param_2,&DAT_18021dc78);
    }
    uVar4 = *(undefined8 *)(param_1[10] + 8);
    *(uint *)(param_2 + 0x10) = *(uint *)(param_2 + 0x10) | 0x20;
    if (*(longlong *)(param_2 + 0x30) == DAT_1802b15e8) {
      FUN_180001ac0(param_2 + 0x30);
    }
    FUN_18001f7a0(*(undefined8 *)(param_2 + 0x30),uVar4,0,0xffffffffffffffff);
  }
  if (*(int *)(&DAT_18020a030 + (longlong)*(int *)((longlong)param_1 + 0x3c) * 4) == 10) {
    if (*(char *)(param_1[0xd] + 0x28) != '\0') {
      *(undefined4 *)(param_2 + 0x38) = 1;
      *(uint *)(param_2 + 0x10) = *(uint *)(param_2 + 0x10) & 0xfffffff7;
    }
    if (*(char *)(param_1[0xd] + 0x29) == '\0') {
      FUN_180193a40(param_2,&DAT_18021dc78);
    }
    lVar2 = param_1[0xd];
  }
  else {
    if (*(int *)(&DAT_18020a030 + (longlong)*(int *)((longlong)param_1 + 0x3c) * 4) != 8)
    goto LAB_18017cec4;
    if (*(char *)(param_1[0xe] + 0x29) == '\0') {
      FUN_180193a40(param_2,&DAT_18021dc78);
    }
    lVar2 = param_1[0xe];
  }
  uVar4 = *(undefined8 *)(lVar2 + 8);
  *(uint *)(param_2 + 0x10) = *(uint *)(param_2 + 0x10) | 0x10;
  if (*(longlong *)(param_2 + 0x28) == DAT_1802b15e8) {
    FUN_180001ac0(param_2 + 0x28);
  }
  FUN_18001f7a0(*(undefined8 *)(param_2 + 0x28),uVar4,0,0xffffffffffffffff);
LAB_18017cec4:
  if ((char)param_1[0x10] != '\0') {
    lVar3 = FUN_180181cf0(param_1,local_48,0);
    *(uint *)(param_2 + 0x10) = *(uint *)(param_2 + 0x10) | 0x40;
    lVar2 = *(longlong *)(param_2 + 0x40);
    if (lVar2 == DAT_1802b15e8) {
      FUN_180001ac0(param_2 + 0x40,lVar3);
    }
    else if (lVar2 != lVar3) {
      FUN_180006470(lVar2,lVar3,0,0xffffffffffffffff);
    }
    if (0xf < local_30) {
      operator_delete(local_48[0]);
    }
  }
  lVar2 = param_1[0xb];
  if ((lVar2 != 0) && (*(char *)((longlong)param_1 + 0x44) == '\0')) {
    lVar3 = *(longlong *)(*(longlong *)(lVar2 + 0x10) + 0x40);
    *(uint *)(param_2 + 0x10) = *(uint *)(param_2 + 0x10) | 0x80;
    *(int *)(param_2 + 0x3c) = (int)((lVar2 - lVar3) / 0x30);
  }
  lVar2 = param_1[0xf];
  lVar3 = FUN_1801c6ed0();
  if (lVar2 != lVar3) {
    lVar2 = param_1[0xf];
    *(uint *)(param_2 + 0x10) = *(uint *)(param_2 + 0x10) | 0x200;
    if (*(longlong *)(param_2 + 0x50) == 0) {
      local_58 = operator_new(0x58);
      uVar4 = 0;
      if (local_58 != (void *)0x0) {
        uVar4 = FUN_1801b51e0(local_58);
      }
      *(undefined8 *)(param_2 + 0x50) = uVar4;
    }
    FUN_1801b92b0(*(undefined8 *)(param_2 + 0x50),lVar2);
  }
  return;
}

