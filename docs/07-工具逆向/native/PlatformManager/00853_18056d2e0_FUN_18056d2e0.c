
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18056d2e0(undefined4 param_1,undefined4 param_2,longlong param_3,undefined8 param_4,
                  undefined4 *param_5)

{
  undefined4 uVar1;
  int iVar2;
  longlong lVar3;
  ulonglong uVar4;
  undefined8 uVar5;
  undefined1 auStackX_8 [32];
  undefined *puStack_40;
  
  puStack_40 = &UNK_18056d2fd;
  lVar3 = FUN_180746640();
  lVar3 = -lVar3;
  uVar4 = _DAT_1808559e0 ^ (ulonglong)(&stack0xffffffffffffffc8 + lVar3);
  *(undefined4 *)(auStackX_8 + lVar3 + -8) = param_1;
  *(undefined4 *)(auStackX_8 + lVar3 + -4) = param_2;
  auStackX_8[lVar3] = 0;
  *(undefined **)((longlong)&puStack_40 + lVar3) = &UNK_18056d33d;
  func_0x000180746610(auStackX_8 + lVar3 + 1,0,0x1ffff);
  *(undefined4 *)(&stack0xfffffffffffffff8 + lVar3) = 0;
  if (*(short *)(param_3 + 0x28) == 2) {
    (&stack0xfffffffffffffffc)[lVar3] = 0x18;
    *(undefined **)((longlong)&puStack_40 + lVar3) = &UNK_18056d362;
    uVar5 = func_0x000180746094(0x1000);
    *(undefined4 *)(&stack0xffffffffffffffe8 + lVar3) = 1;
    *(undefined **)((longlong)&puStack_40 + lVar3) = &UNK_18056d37d;
    uVar1 = FUN_180085400(uVar5,0,1,&stack0xfffffffffffffffc + lVar3);
    *(undefined4 *)(&stack0xfffffffffffffff8 + lVar3) = uVar1;
    *(undefined **)((longlong)&puStack_40 + lVar3) = &UNK_18056d38d;
    uVar1 = func_0x00018074668e(param_3 + 0xa6);
    *(undefined4 *)(&stack0xffffffffffffffe8 + lVar3) = uVar1;
    *(undefined **)((longlong)&puStack_40 + lVar3) = &UNK_18056d3a7;
    uVar1 = FUN_180085400(uVar5,*(undefined4 *)(&stack0xfffffffffffffff8 + lVar3),2,param_3 + 0xa6);
    *(undefined4 *)(&stack0xfffffffffffffff8 + lVar3) = uVar1;
    *(undefined4 *)(&stack0xffffffffffffffe8 + lVar3) = 4;
    *(undefined **)((longlong)&puStack_40 + lVar3) = &UNK_18056d3c6;
    uVar1 = FUN_180085400(uVar5,uVar1,0xb,auStackX_8 + lVar3 + -8);
    *(undefined4 *)(&stack0xffffffffffffffe8 + lVar3) = 4;
    *(undefined4 *)(&stack0xfffffffffffffff8 + lVar3) = uVar1;
    *(undefined **)((longlong)&puStack_40 + lVar3) = &UNK_18056d3e1;
    uVar1 = FUN_180085400(uVar5,uVar1,0xc,auStackX_8 + lVar3 + -4);
    *(undefined4 *)(&stack0xfffffffffffffff8 + lVar3) = uVar1;
    *(undefined4 *)(&stack0xffffffffffffffe8 + lVar3) = 8;
    *(undefined **)((longlong)&puStack_40 + lVar3) = &UNK_18056d3ff;
    uVar1 = FUN_180085400(uVar5,uVar1,7,param_3 + 0x2c);
    *(undefined1 **)(&stack0xfffffffffffffff0 + lVar3) = &stack0xfffffffffffffff8 + lVar3;
    *(undefined4 *)(&stack0xfffffffffffffff8 + lVar3) = uVar1;
    *(undefined4 *)(&stack0xffffffffffffffe8 + lVar3) = 0x20000;
    *(undefined **)((longlong)&puStack_40 + lVar3) = &UNK_18056d428;
    iVar2 = FUN_1804cdb40(param_3,uVar5,uVar1,auStackX_8 + lVar3);
    *(undefined **)((longlong)&puStack_40 + lVar3) = &UNK_18056d432;
    func_0x00018074608e(uVar5);
    if (iVar2 == 0) {
      *(undefined **)((longlong)&puStack_40 + lVar3) = &UNK_18056d44c;
      func_0x000180746604(param_4,auStackX_8 + lVar3,
                          (longlong)*(int *)(&stack0xfffffffffffffff8 + lVar3));
      *param_5 = *(undefined4 *)(&stack0xfffffffffffffff8 + lVar3);
    }
  }
  *(undefined **)((longlong)&puStack_40 + lVar3) = &UNK_18056d46b;
  FUN_180745b60(uVar4 ^ (ulonglong)(&stack0xffffffffffffffc8 + lVar3));
  return;
}

