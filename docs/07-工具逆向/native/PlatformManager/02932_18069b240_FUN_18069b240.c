
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18069b240(longlong param_1,longlong *param_2)

{
  longlong lVar1;
  char cVar2;
  longlong lVar3;
  longlong *plVar4;
  longlong *plVar5;
  int iVar6;
  longlong lVar7;
  longlong *plVar8;
  undefined1 auStack_138 [32];
  longlong lStack_118;
  undefined8 uStack_110;
  undefined8 uStack_108;
  undefined4 uStack_100;
  undefined4 uStack_fc;
  undefined4 uStack_f8;
  undefined4 uStack_f4;
  undefined1 auStack_f0 [16];
  undefined8 uStack_e0;
  undefined8 uStack_d8;
  undefined1 auStack_d0 [16];
  undefined8 uStack_c0;
  undefined8 uStack_b8;
  undefined1 auStack_b0 [16];
  undefined8 uStack_a0;
  undefined8 uStack_98;
  undefined1 auStack_90 [16];
  undefined8 uStack_80;
  undefined8 uStack_78;
  undefined1 auStack_70 [16];
  undefined8 uStack_60;
  undefined8 uStack_58;
  ulonglong uStack_48;
  
  uStack_110 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_138;
  lVar1 = param_1 + 8;
  lStack_118 = lVar1;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  uStack_d8 = 0xf;
  uStack_e0 = 0;
  auStack_f0[0] = 0;
  uStack_b8 = 0xf;
  uStack_c0 = 0;
  auStack_d0[0] = 0;
  uStack_98 = 0xf;
  uStack_a0 = 0;
  auStack_b0[0] = 0;
  uStack_78 = 0xf;
  uStack_80 = 0;
  auStack_90[0] = 0;
  uStack_58 = 0xf;
  uStack_60 = 0;
  auStack_70[0] = 0;
  uStack_108 = 0;
  uStack_100 = 0;
  uStack_f4 = 0xffffffff;
  FUN_180577de0(auStack_f0,&UNK_1807c90ad,0);
  FUN_180577de0(auStack_d0,&UNK_1807c90ad,0);
  FUN_180577de0(auStack_b0,&UNK_1807c90ad,0);
  FUN_180577de0(auStack_90,&UNK_1807c90ad,0);
  uStack_fc = 1;
  uStack_f8 = 1;
  FUN_180577de0(auStack_70,&UNK_1807c90ad,0);
  plVar8 = (longlong *)**(longlong **)(param_1 + 0x30);
  if (plVar8 != *(longlong **)(param_1 + 0x30)) {
    do {
      if (((longlong *)plVar8[5] != (longlong *)0x0) &&
         ((iVar6 = (**(code **)(*(longlong *)plVar8[5] + 0xf0))(), iVar6 < 10000 ||
          (iVar6 = (**(code **)(*(longlong *)plVar8[5] + 0xf0))(), 0x2af6 < iVar6)))) {
        uStack_108 = 0;
        uStack_100 = 0;
        uStack_f4 = 0xffffffff;
        FUN_180577de0(auStack_f0,&UNK_1807c90ad,0);
        FUN_180577de0(auStack_d0,&UNK_1807c90ad,0);
        FUN_180577de0(auStack_b0,&UNK_1807c90ad,0);
        FUN_180577de0(auStack_90,&UNK_1807c90ad,0);
        uStack_fc = 1;
        uStack_f8 = 1;
        FUN_180577de0(auStack_70,&UNK_1807c90ad,0);
        (**(code **)(*(longlong *)plVar8[5] + 0x80))((longlong *)plVar8[5],&uStack_108);
        lVar3 = *param_2;
        lVar7 = FUN_1805a3050();
        if (param_2[1] == 0x147ae147ae147ad) {
          __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
          break;
        }
        param_2[1] = param_2[1] + 1;
        *(longlong *)(lVar3 + 8) = lVar7;
        **(longlong **)(lVar7 + 8) = lVar7;
      }
      if (*(char *)((longlong)plVar8 + 0x19) == '\0') {
        plVar4 = (longlong *)plVar8[2];
        if (*(char *)((longlong)plVar4 + 0x19) == '\0') {
          cVar2 = *(char *)(*plVar4 + 0x19);
          plVar8 = plVar4;
          plVar4 = (longlong *)*plVar4;
          while (cVar2 == '\0') {
            cVar2 = *(char *)(*plVar4 + 0x19);
            plVar8 = plVar4;
            plVar4 = (longlong *)*plVar4;
          }
        }
        else {
          cVar2 = *(char *)(plVar8[1] + 0x19);
          plVar5 = (longlong *)plVar8[1];
          plVar4 = plVar8;
          while ((plVar8 = plVar5, cVar2 == '\0' && (plVar4 == (longlong *)plVar8[2]))) {
            cVar2 = *(char *)(plVar8[1] + 0x19);
            plVar5 = (longlong *)plVar8[1];
            plVar4 = plVar8;
          }
        }
      }
    } while (plVar8 != *(longlong **)(param_1 + 0x30));
  }
  FUN_18059dba0(&uStack_108);
  if (lVar1 != 0) {
    LeaveCriticalSection(lVar1);
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_138);
  return;
}

