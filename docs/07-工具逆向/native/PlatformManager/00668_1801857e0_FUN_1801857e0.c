
int FUN_1801857e0(longlong *param_1,longlong param_2,longlong param_3,int param_4)

{
  undefined *puVar1;
  longlong lVar2;
  ulonglong uVar3;
  longlong lVar4;
  undefined8 uVar5;
  undefined *apuStack_a0 [3];
  undefined4 uStack_88;
  undefined *puStack_80;
  undefined1 auStack_78 [8];
  undefined *puStack_70;
  undefined4 uStack_64;
  longlong lStack_60;
  undefined8 uStack_58;
  undefined4 uStack_4c;
  undefined4 uStack_48;
  undefined4 uStack_44;
  longlong lStack_40;
  int iStack_34;
  longlong lStack_30;
  longlong *plStack_28;
  longlong lStack_20;
  longlong lStack_18;
  int iStack_10;
  
  lStack_30 = 0;
  iStack_34 = 0;
  if (((param_1 != (longlong *)0x0) && (param_3 != 0)) && (param_2 != 0)) {
    apuStack_a0[0] = &UNK_180185837;
    plStack_28 = param_1;
    lStack_20 = param_2;
    lStack_18 = param_3;
    iStack_10 = param_4;
    uVar3 = func_0x00018074668e(param_2);
    if (uVar3 < 0x20) {
      apuStack_a0[0] = &UNK_180185868;
      lStack_30 = func_0x0001807466ac(1);
      if (lStack_30 == 0) {
        return 3;
      }
      apuStack_a0[0] = &UNK_18018589b;
      uStack_48 = FUN_180185a60(lStack_30 + 0x28);
      *(longlong *)(lStack_30 + 0x18) = lStack_18;
      lStack_40 = lStack_20;
      uStack_44 = 0;
      uStack_4c = 0xffff;
      apuStack_a0[0] = &UNK_1801858e0;
      uStack_58 = func_0x0001807466a6(lStack_30 + 0x54,lStack_20);
      apuStack_a0[0] = &UNK_180185900;
      iStack_34 = FUN_180002bf4(lStack_30 + 0x20,uStack_44,uStack_4c);
      if (iStack_34 == 0) {
        puStack_80 = (undefined *)(lStack_30 + 0x50);
        uStack_88 = 0;
        uStack_64 = 0;
        lStack_60 = (longlong)puStack_80;
        iStack_34 = FUN_180002f0c(lStack_30 + 0x48,FUN_1801853c0,lStack_30,0);
        if (iStack_34 == 0) {
          if (iStack_10 == 0) {
            lRam000000018085df50 = lStack_30;
          }
          else {
            puStack_70 = &UNK_1807c4e97;
            apuStack_a0[0] = &UNK_1801859ae;
            iStack_34 = FUN_180146440(lStack_30);
            *(longlong *)lStack_30 = lStack_30;
            puStack_80 = &UNK_1801859c6;
            lVar4 = FUN_180746640();
            puVar1 = puStack_70;
            lVar4 = -lVar4;
            *(undefined **)((longlong)apuStack_a0 + lVar4) = &UNK_1801859dc;
            uVar5 = func_0x000180185f90(puVar1,auStack_78 + lVar4);
            lVar2 = lStack_30;
            *(undefined **)((longlong)apuStack_a0 + lVar4) = &UNK_1801859fd;
            FUN_180147a00(lVar2,uVar5,100,FUN_180185a80);
          }
          *plStack_28 = lStack_30;
          return 0;
        }
        *(undefined8 *)(lStack_30 + 0x48) = 0;
      }
      else {
        iStack_34 = 3;
      }
      apuStack_a0[0] = &UNK_180185a3e;
      FUN_180185d50(lStack_30,iStack_10);
      return iStack_34;
    }
  }
  return 2;
}

