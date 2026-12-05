
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18056d1ac(int param_1,ulonglong param_2,longlong *param_3)

{
  int iVar1;
  int iVar2;
  longlong lVar3;
  longlong lVar4;
  longlong lVar5;
  undefined8 uVar6;
  undefined1 auStackX_18 [8];
  undefined *puStack_20;
  
  puStack_20 = &UNK_18056d1c5;
  lVar3 = FUN_180746640();
  lVar3 = -lVar3;
  *(ulonglong *)(&stack0x00005f18 + lVar3) =
       _DAT_1808559e0 ^ (ulonglong)(&stack0xffffffffffffffe8 + lVar3);
  lVar4 = 0;
  if ((param_1 == 2) && (param_3 != (longlong *)0x0)) {
    *param_3 = 0;
    *(undefined4 *)(&stack0x00000008 + lVar3) = 0x80;
    *(undefined **)((longlong)&puStack_20 + lVar3) = &UNK_18056d209;
    iVar1 = FUN_18056cccc(param_2 & 0xffffffff,auStackX_18 + lVar3,&stack0x00000008 + lVar3);
    if (iVar1 != 0) goto code_r0x00018056d2b2;
    *(undefined **)((longlong)&puStack_20 + lVar3) = &UNK_18056d218;
    lVar4 = FUN_180001d20();
    if (*(int *)(&stack0x00000008 + lVar3) != 0) {
      *(undefined **)((longlong)&puStack_20 + lVar3) = &UNK_18056d226;
      iVar2 = func_0x0001800742f0();
      iVar1 = 0;
      do {
        *(undefined **)((longlong)&puStack_20 + lVar3) = &UNK_18056d23d;
        lVar5 = FUN_180085580(auStackX_18 + (longlong)iVar1 * 0xbe + lVar3);
        if ((iVar2 == 0) && (lVar5 != 0)) {
          *(undefined **)((longlong)&puStack_20 + lVar3) = &UNK_18056d252;
          FUN_18056cf9c(lVar5);
          *(undefined **)((longlong)&puStack_20 + lVar3) = &UNK_18056d25d;
          FUN_180001c00(lVar4,lVar5);
        }
        iVar1 = iVar1 + 1;
      } while (iVar1 != *(int *)(&stack0x00000008 + lVar3));
    }
  }
  if (lVar4 != 0) {
    *(undefined **)((longlong)&puStack_20 + lVar3) = &UNK_18056d274;
    uVar6 = func_0x0001800024e8(lVar4);
    *(undefined **)((longlong)&puStack_20 + lVar3) = &UNK_18056d27f;
    iVar1 = func_0x00018074668e(uVar6);
    *(undefined **)((longlong)&puStack_20 + lVar3) = &UNK_18056d287;
    lVar5 = FUN_18008b400(iVar1 + 1);
    *param_3 = lVar5;
    if (lVar5 != 0) {
      *(undefined **)((longlong)&puStack_20 + lVar3) = &UNK_18056d29b;
      func_0x0001807466a6(lVar5,uVar6);
    }
    *(undefined **)((longlong)&puStack_20 + lVar3) = &UNK_18056d2aa;
    func_0x00018074608e(uVar6);
    *(undefined **)((longlong)&puStack_20 + lVar3) = &UNK_18056d2b2;
    FUN_180001158(lVar4);
  }
code_r0x00018056d2b2:
  *(undefined **)((longlong)&puStack_20 + lVar3) = &UNK_18056d2c4;
  FUN_180745b60(*(ulonglong *)(&stack0x00005f18 + lVar3) ^
                (ulonglong)(&stack0xffffffffffffffe8 + lVar3));
  return;
}

