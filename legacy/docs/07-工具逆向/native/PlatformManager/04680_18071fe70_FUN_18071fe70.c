
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18071fe70(longlong *param_1,longlong *param_2,undefined8 param_3)

{
  longlong *plVar1;
  undefined8 uVar2;
  undefined8 *******pppppppuVar3;
  undefined1 *puVar4;
  undefined8 *******pppppppuVar5;
  ulonglong uVar6;
  undefined1 auStack_d8 [32];
  undefined1 auStack_b8 [8];
  undefined8 uStack_b0;
  undefined1 uStack_a8;
  undefined7 uStack_a7;
  ulonglong uStack_98;
  ulonglong uStack_90;
  undefined8 ******appppppuStack_88 [2];
  ulonglong uStack_78;
  ulonglong uStack_70;
  undefined1 auStack_68 [56];
  ulonglong uStack_30;
  
  uStack_b0 = 0xfffffffffffffffe;
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_d8;
  plVar1 = (longlong *)(**(code **)(*param_2 + 0xa8))(param_2);
  switch(*(undefined4 *)(&UNK_180762cf0 + (longlong)*(int *)(*param_1 + 0x3c) * 4)) {
  case 1:
    (**(code **)(*plVar1 + 0x80))(plVar1,param_2);
    (**(code **)(*plVar1 + 0x80))(plVar1,param_3,*param_1);
    break;
  case 2:
    (**(code **)(*plVar1 + 0x88))(plVar1,param_2);
    (**(code **)(*plVar1 + 0x88))(plVar1,param_3,*param_1);
    break;
  case 3:
    (**(code **)(*plVar1 + 0x90))(plVar1,param_2);
    (**(code **)(*plVar1 + 0x90))(plVar1,param_3,*param_1);
    break;
  case 4:
    (**(code **)(*plVar1 + 0x98))(plVar1,param_2);
    (**(code **)(*plVar1 + 0x98))(plVar1,param_3,*param_1);
    break;
  default:
    auStack_b8[0] = 0;
    uVar2 = func_0x0001806e5510(auStack_68,2,&UNK_180770460,0x683);
    uVar2 = FUN_1806e5700(uVar2,&UNK_1807709a8);
    func_0x0001806e5630(auStack_b8,uVar2);
    FUN_1806e55d0(auStack_68);
    break;
  case 7:
    (**(code **)(*plVar1 + 0xb0))(plVar1,param_2);
    (**(code **)(*plVar1 + 0xb0))(plVar1,param_3,*param_1);
    break;
  case 9:
    (**(code **)(*plVar1 + 0xb8))(plVar1,appppppuStack_88,param_2,*param_1);
    (**(code **)(*plVar1 + 0xb8))(plVar1,&uStack_a8,param_3,*param_1);
    uVar6 = uStack_70;
    pppppppuVar5 = (undefined8 *******)appppppuStack_88[0];
    puVar4 = &uStack_a8;
    if (0xf < uStack_90) {
      puVar4 = (undefined1 *)CONCAT71(uStack_a7,uStack_a8);
    }
    pppppppuVar3 = appppppuStack_88;
    if (0xf < uStack_70) {
      pppppppuVar3 = (undefined8 *******)appppppuStack_88[0];
    }
    if (uStack_78 < uStack_98) {
      uStack_98 = uStack_78;
    }
    if (uStack_98 != 0) {
      func_0x00018074660a(pppppppuVar3,puVar4);
    }
    if (0xf < uStack_90) {
      func_0x000180745cac(CONCAT71(uStack_a7,uStack_a8));
      pppppppuVar5 = (undefined8 *******)appppppuStack_88[0];
      uVar6 = uStack_70;
    }
    uStack_90 = 0xf;
    uStack_98 = 0;
    uStack_a8 = 0;
    if (0xf < uVar6) {
      func_0x000180745cac(pppppppuVar5);
    }
  }
  FUN_180745b60(uStack_30 ^ (ulonglong)auStack_d8);
  return;
}

