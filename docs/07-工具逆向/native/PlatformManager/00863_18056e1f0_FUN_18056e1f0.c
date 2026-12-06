
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18056e1f0(undefined4 param_1)

{
  undefined4 uVar1;
  int iVar2;
  longlong lVar3;
  ulonglong uVar4;
  longlong lStackX_20;
  undefined1 uStack_20018;
  undefined1 auStack_20017 [131079];
  undefined *puStack_10;
  
  puStack_10 = &UNK_18056e20d;
  lVar3 = FUN_180746640();
  lVar3 = -lVar3;
  uVar4 = _DAT_1808559e0 ^ (ulonglong)(&stack0xfffffffffffffff8 + lVar3);
  *(undefined4 *)(&stack0x0000003c + lVar3) = param_1;
  *(undefined4 *)(&stack0x00000038 + lVar3) = 0;
  *(undefined2 *)(&stack0x00000048 + lVar3) = 0;
  *(undefined **)((longlong)&puStack_10 + lVar3) = &UNK_18056e242;
  func_0x000180746610(&stack0x0000004a + lVar3,0,0xbc);
  *(undefined4 *)(&stack0x00000040 + lVar3) = 0x4a;
  uStack_20018 = 0;
  *(undefined **)((longlong)&puStack_10 + lVar3) = &UNK_18056e25f;
  func_0x000180746610(auStack_20017,0,0x1ffff);
  *(undefined **)((longlong)&puStack_10 + lVar3) = &UNK_18056e268;
  func_0x0001800852fc(&uStack_20018);
  *(undefined4 *)(&stack0x00000048 + lVar3) = 0x30004;
  *(undefined **)((longlong)&puStack_10 + lVar3) = &UNK_18056e289;
  FUN_180085310(&uStack_20018,0x100,&stack0x00000040 + lVar3,4);
  *(undefined **)((longlong)&puStack_10 + lVar3) = &UNK_18056e2a2;
  FUN_180085310(&uStack_20018,0x300,&stack0x00000048 + lVar3,0xbe);
  *(undefined **)((longlong)&puStack_10 + lVar3) = &UNK_18056e2b8;
  FUN_180085310(&uStack_20018,0x30f,&stack0x0000003c + lVar3,4);
  *(undefined **)((longlong)&puStack_10 + lVar3) = &UNK_18056e2c1;
  FUN_180085144(&uStack_20018);
  *(undefined **)((longlong)&puStack_10 + lVar3) = &UNK_18056e2ce;
  uVar1 = func_0x00018056cd64(&stack0x00000048 + lVar3);
  *(undefined4 *)(&stack0x00000028 + lVar3) = 30000;
  *(undefined1 **)((longlong)&lStackX_20 + lVar3) = &stack0x00000038 + lVar3;
  *(undefined4 *)(&stack0x00000018 + lVar3) = 0x20000;
  *(undefined **)((longlong)&puStack_10 + lVar3) = &UNK_18056e2f7;
  iVar2 = FUN_1802227f0(uVar1,&uStack_20018);
  if (iVar2 == 0) {
    *(undefined **)((longlong)&puStack_10 + lVar3) = &UNK_18056e30e;
    FUN_180085374(&uStack_20018,0x102,&stack0x00000038 + lVar3);
  }
  *(undefined **)((longlong)&puStack_10 + lVar3) = &UNK_18056e331;
  FUN_180745b60(uVar4 ^ (ulonglong)(&stack0xfffffffffffffff8 + lVar3));
  return;
}

