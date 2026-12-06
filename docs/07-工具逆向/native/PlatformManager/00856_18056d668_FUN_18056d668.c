
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18056d668(longlong param_1,longlong param_2)

{
  int iVar1;
  undefined4 uVar2;
  longlong lVar3;
  ulonglong uVar4;
  longlong lVar5;
  undefined4 auStackX_8 [2];
  longlong lStackX_10;
  undefined1 uStack_20028;
  undefined1 auStack_20027 [131079];
  undefined *puStack_20;
  
  puStack_20 = &UNK_18056d688;
  lVar3 = FUN_180746640();
  lVar3 = -lVar3;
  uVar4 = _DAT_1808559e0 ^ (ulonglong)(&stack0xffffffffffffffe8 + lVar3);
  *(undefined4 *)(&stack0x00000028 + lVar3) = 0;
  *(undefined2 *)(&stack0x00000038 + lVar3) = 0;
  *(undefined **)((longlong)&puStack_20 + lVar3) = &UNK_18056d6bf;
  func_0x000180746610(&stack0x0000003a + lVar3,0,0xbc);
  uStack_20028 = 0;
  *(undefined **)((longlong)&puStack_20 + lVar3) = &UNK_18056d6d4;
  func_0x000180746610(auStack_20027,0,0x1ffff);
  *(undefined4 *)(&stack0x0000002c + lVar3) = 0x47;
  if (param_1 != 0) {
    *(undefined **)((longlong)&puStack_20 + lVar3) = &UNK_18056d6ed;
    lVar5 = func_0x00018074668e(param_1);
    if (lVar5 != 0) {
      *(undefined4 *)(&stack0x00000038 + lVar3) = 0x30004;
      *(undefined **)((longlong)&puStack_20 + lVar3) = &UNK_18056d70b;
      func_0x0001800852fc(&uStack_20028);
      *(undefined **)((longlong)&puStack_20 + lVar3) = &UNK_18056d721;
      FUN_180085310(&uStack_20028,0x100,&stack0x0000002c + lVar3,4);
      *(undefined **)((longlong)&puStack_20 + lVar3) = &UNK_18056d73a;
      FUN_180085310(&uStack_20028,0x300,&stack0x00000038 + lVar3,0xbe);
      *(undefined **)((longlong)&puStack_20 + lVar3) = &UNK_18056d742;
      iVar1 = func_0x00018074668e(param_1);
      *(undefined **)((longlong)&puStack_20 + lVar3) = &UNK_18056d757;
      FUN_180085310(&uStack_20028,0x701,param_1,iVar1 + 1);
      if (param_2 != 0) {
        *(undefined **)((longlong)&puStack_20 + lVar3) = &UNK_18056d764;
        lVar5 = func_0x00018074668e(param_2);
        if (lVar5 != 0) {
          *(undefined **)((longlong)&puStack_20 + lVar3) = &UNK_18056d771;
          iVar1 = func_0x00018074668e(param_2);
          *(undefined **)((longlong)&puStack_20 + lVar3) = &UNK_18056d786;
          FUN_180085310(&uStack_20028,0x312,param_2,iVar1 + 1);
        }
      }
      *(undefined **)((longlong)&puStack_20 + lVar3) = &UNK_18056d78f;
      FUN_180085144(&uStack_20028);
      *(undefined **)((longlong)&puStack_20 + lVar3) = &UNK_18056d79c;
      uVar2 = func_0x00018056cd64(&stack0x00000038 + lVar3);
      *(undefined4 *)(&stack0x00000018 + lVar3) = uRam0000000180855980;
      *(undefined1 **)((longlong)&lStackX_10 + lVar3) = &stack0x00000028 + lVar3;
      *(undefined4 *)((longlong)auStackX_8 + lVar3) = 0x20000;
      *(undefined **)((longlong)&puStack_20 + lVar3) = &UNK_18056d7c7;
      iVar1 = FUN_1802227f0(uVar2,&uStack_20028);
      if (iVar1 == 0) {
        *(undefined **)((longlong)&puStack_20 + lVar3) = &UNK_18056d7de;
        FUN_180085374(&uStack_20028,0x102,&stack0x00000028 + lVar3);
      }
    }
  }
  *(undefined **)((longlong)&puStack_20 + lVar3) = &UNK_18056d809;
  FUN_180745b60(uVar4 ^ (ulonglong)(&stack0xffffffffffffffe8 + lVar3));
  return;
}

