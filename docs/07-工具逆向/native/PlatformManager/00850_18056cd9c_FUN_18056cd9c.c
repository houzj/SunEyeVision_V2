
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18056cd9c(undefined8 param_1,int param_2,longlong *param_3)

{
  int iVar1;
  undefined4 uVar2;
  longlong lVar3;
  ulonglong uVar4;
  longlong lVar5;
  longlong lVar6;
  undefined4 auStackX_8 [2];
  undefined4 auStackX_18 [2];
  undefined2 uStack_200e8;
  undefined1 auStack_200e6 [26];
  undefined1 auStack_200cc [164];
  undefined1 uStack_20028;
  undefined1 auStack_20027 [131079];
  undefined *puStack_20;
  
  puStack_20 = &UNK_18056cdbc;
  lVar3 = FUN_180746640();
  lVar3 = -lVar3;
  uVar4 = _DAT_1808559e0 ^ (ulonglong)(&stack0xffffffffffffffe8 + lVar3);
  *(undefined4 *)(&stack0x00000028 + lVar3) = 0;
  uStack_200e8 = 0;
  *(undefined **)((longlong)&puStack_20 + lVar3) = &UNK_18056cdf6;
  func_0x000180746610(auStack_200e6,0,0xbc);
  *(undefined4 *)(&stack0x0000002c + lVar3) = 0x48;
  uStack_20028 = 0;
  *(undefined **)((longlong)&puStack_20 + lVar3) = &UNK_18056ce13;
  func_0x000180746610(auStack_20027,0,0x1ffff);
  *(undefined **)((longlong)&puStack_20 + lVar3) = &UNK_18056ce1f;
  iVar1 = FUN_180086930(param_1,&uStack_200e8);
  if (((iVar1 == 0) && (param_2 == 3)) && (param_3 != (longlong *)0x0)) {
    *(undefined **)((longlong)&puStack_20 + lVar3) = &UNK_18056ce42;
    func_0x0001800852fc(&uStack_20028);
    *(undefined4 *)(&stack0x00000038 + lVar3) = 1;
    *(undefined **)((longlong)&puStack_20 + lVar3) = &UNK_18056ce58;
    func_0x0001807466a6(&stack0x0000004c + lVar3,auStack_200cc);
    *(undefined **)((longlong)&puStack_20 + lVar3) = &UNK_18056ce7a;
    FUN_180085310(&uStack_20028,0x103,&stack0x00000038 + lVar3,0x58);
    *(undefined **)((longlong)&puStack_20 + lVar3) = &UNK_18056ce92;
    FUN_180085310(&uStack_20028,0x100,&stack0x0000002c + lVar3,4);
    *(undefined **)((longlong)&puStack_20 + lVar3) = &UNK_18056ceaa;
    FUN_180085310(&uStack_20028,0x300,&uStack_200e8,0xbe);
    *(undefined **)((longlong)&puStack_20 + lVar3) = &UNK_18056ceb3;
    FUN_180085144(&uStack_20028);
    *(undefined **)((longlong)&puStack_20 + lVar3) = &UNK_18056cebf;
    uVar2 = func_0x00018056cd64(&uStack_200e8);
    *(undefined4 *)((longlong)auStackX_18 + lVar3) = uRam0000000180855978;
    *(undefined1 **)(&stack0x00000010 + lVar3) = &stack0x00000028 + lVar3;
    *(undefined4 *)((longlong)auStackX_8 + lVar3) = 0x20000;
    *(undefined **)((longlong)&puStack_20 + lVar3) = &UNK_18056ceea;
    iVar1 = FUN_1802227f0(uVar2,&uStack_20028);
    if (iVar1 == 0) {
      *(undefined **)((longlong)&puStack_20 + lVar3) = &UNK_18056cf03;
      lVar5 = FUN_180085374(&uStack_20028,0x102,&stack0x00000028 + lVar3);
      if ((lVar5 != 0) && (*(int *)(&stack0x00000028 + lVar3) == 4)) {
        *(undefined **)((longlong)&puStack_20 + lVar3) = &UNK_18056cf24;
        lVar5 = FUN_180085374(&uStack_20028,0x702,&stack0x00000028 + lVar3);
        if ((lVar5 != 0) && (*(int *)(&stack0x00000028 + lVar3) != 0)) {
          *(undefined **)((longlong)&puStack_20 + lVar3) = &UNK_18056cf42;
          lVar6 = func_0x0001807466ac(1,0x8c);
          *param_3 = lVar6;
          if (lVar6 != 0) {
            *(undefined **)((longlong)&puStack_20 + lVar3) = &UNK_18056cf5b;
            func_0x000180746604(lVar6,lVar5,0x8c);
          }
        }
      }
    }
  }
  *(undefined **)((longlong)&puStack_20 + lVar3) = &UNK_18056cf81;
  FUN_180745b60(uVar4 ^ (ulonglong)(&stack0xffffffffffffffe8 + lVar3));
  return;
}

