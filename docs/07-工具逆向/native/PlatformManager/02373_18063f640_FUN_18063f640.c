
void FUN_18063f640(longlong param_1,undefined1 param_2,undefined8 param_3)

{
  ulonglong uVar1;
  undefined8 **ppuVar2;
  undefined8 **ppuVar3;
  undefined8 *puVar4;
  undefined8 uVar5;
  code *pcVar6;
  undefined8 *puVar7;
  undefined8 *puVar8;
  undefined1 auStackX_10 [16];
  undefined8 *puStackX_20;
  undefined8 *puStack_168;
  longlong lStack_160;
  longlong lStack_158;
  undefined8 *puStack_150;
  longlong lStack_148;
  undefined8 *puStack_140;
  longlong lStack_138;
  longlong lStack_130;
  longlong lStack_128;
  undefined8 *puStack_120;
  longlong lStack_118;
  undefined8 *puStack_110;
  longlong lStack_108;
  longlong lStack_100;
  longlong lStack_f8;
  longlong lStack_f0;
  longlong lStack_e8;
  longlong lStack_e0;
  longlong lStack_d8;
  longlong lStack_d0;
  longlong lStack_c8;
  undefined8 *puStack_c0;
  longlong lStack_b8;
  undefined8 *puStack_b0;
  longlong lStack_a8;
  longlong lStack_a0;
  longlong lStack_98;
  longlong lStack_90;
  longlong lStack_88;
  longlong lStack_80;
  longlong lStack_78;
  undefined8 *puStack_70;
  longlong lStack_68;
  longlong lStack_60;
  longlong lStack_58;
  longlong lStack_50;
  longlong lStack_48;
  longlong alStack_40 [3];
  
  alStack_40[1] = 0xfffffffffffffffe;
  switch(param_2) {
  case 0x21:
    puVar7 = (undefined8 *)FUN_180647a90(&lStack_58,param_3);
    puStackX_20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_1806453e0(param_1 + 0x78,&puStackX_20);
    if (puStackX_20 != (undefined8 *)0x0) {
      (**(code **)*puStackX_20)(puStackX_20,1);
    }
    if (lStack_58 != 0) {
      __3_YAXPEAX_Z();
    }
    break;
  default:
    FUN_180647b60(&puStack_168);
    puVar7 = puStack_168;
    if (-puStack_168[5] - 1 < 2) {
      __Xlength_error_std__YAXPEBD_Z(&UNK_1807c5848);
      pcVar6 = (code *)swi(3);
      (*pcVar6)();
      return;
    }
    uVar1 = puStack_168[5] + 1;
    if (uVar1 == 0xffffffffffffffff) {
      __Xlength_error_std__YAXPEBD_Z(&UNK_1807c5848);
      pcVar6 = (code *)swi(3);
      (*pcVar6)();
      return;
    }
    if ((ulonglong)puStack_168[6] < uVar1) {
      FUN_180578230(puStack_168 + 3,uVar1);
    }
    else if (uVar1 == 0) {
      puStack_168[5] = 0;
      if ((ulonglong)puStack_168[6] < 0x10) {
        puVar8 = puStack_168 + 3;
      }
      else {
        puVar8 = (undefined8 *)puStack_168[3];
      }
      *(undefined1 *)puVar8 = 0;
    }
    if (uVar1 != 0) {
      if ((ulonglong)puStack_168[6] < 0x10) {
        puVar8 = puStack_168 + 3;
      }
      else {
        puVar8 = (undefined8 *)puStack_168[3];
      }
      *(undefined1 *)((longlong)puVar8 + puStack_168[5]) = 0x25;
      puStack_168[5] = uVar1;
      if ((ulonglong)puStack_168[6] < 0x10) {
        puVar8 = puStack_168 + 3;
      }
      else {
        puVar8 = (undefined8 *)puStack_168[3];
      }
      *(undefined1 *)((longlong)puVar8 + uVar1) = 0;
    }
    FUN_180581f70(puStack_168 + 3,1,param_2);
    puStack_168 = (undefined8 *)0x0;
    puStackX_20 = puVar7;
    ppuVar2 = *(undefined8 ***)(param_1 + 0x80);
    puVar8 = puVar7;
    if ((&puStackX_20 < ppuVar2) &&
       (ppuVar3 = *(undefined8 ***)(param_1 + 0x78), ppuVar3 <= &puStackX_20)) {
      if (ppuVar2 == *(undefined8 ***)(param_1 + 0x88)) {
        FUN_180646220(param_1 + 0x78);
      }
      puVar7 = (undefined8 *)
               (*(longlong *)(param_1 + 0x78) +
               ((longlong)&puStackX_20 - (longlong)ppuVar3 >> 3) * 8);
      puVar4 = *(undefined8 **)(param_1 + 0x80);
      if (puVar4 != (undefined8 *)0x0) {
        uVar5 = *puVar7;
        *puVar7 = 0;
        *puVar4 = uVar5;
        puVar8 = puStackX_20;
      }
    }
    else {
      if (ppuVar2 == *(undefined8 ***)(param_1 + 0x88)) {
        FUN_180646220(param_1 + 0x78);
      }
      if (*(undefined8 **)(param_1 + 0x80) != (undefined8 *)0x0) {
        puVar8 = (undefined8 *)0x0;
        **(undefined8 **)(param_1 + 0x80) = puVar7;
      }
    }
    *(longlong *)(param_1 + 0x80) = *(longlong *)(param_1 + 0x80) + 8;
    if (puVar8 != (undefined8 *)0x0) {
      (**(code **)*puVar8)(puVar8,1);
    }
    break;
  case 0x23:
    puVar7 = (undefined8 *)FUN_180647a30(&lStack_68,param_3);
    puStackX_20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_1806453e0(param_1 + 0x78,&puStackX_20);
    if (puStackX_20 != (undefined8 *)0x0) {
      (**(code **)*puStackX_20)(puStackX_20,1);
    }
    if (lStack_68 != 0) {
      __3_YAXPEAX_Z();
    }
    break;
  case 0x24:
    puVar7 = (undefined8 *)FUN_180647910(&lStack_98,param_3);
    puStackX_20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_1806453e0(param_1 + 0x78,&puStackX_20);
    if (puStackX_20 != (undefined8 *)0x0) {
      (**(code **)*puStackX_20)(puStackX_20,1);
    }
    if (lStack_98 != 0) {
      __3_YAXPEAX_Z();
    }
    break;
  case 0x25:
    auStackX_10[0] = 0x25;
    puVar7 = (undefined8 *)FUN_180647af0(&lStack_48,auStackX_10);
    puStackX_20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_1806453e0(param_1 + 0x78,&puStackX_20);
    if (puStackX_20 != (undefined8 *)0x0) {
      (**(code **)*puStackX_20)(puStackX_20,1);
    }
    if (lStack_48 != 0) {
      __3_YAXPEAX_Z();
    }
    break;
  case 0x2b:
    puVar7 = (undefined8 *)FUN_180646c40(&lStack_80,param_3);
    puStackX_20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_1806453e0(param_1 + 0x78,&puStackX_20);
    if (puStackX_20 != (undefined8 *)0x0) {
      (**(code **)*puStackX_20)(puStackX_20,1);
    }
    if (lStack_80 != 0) {
      *(undefined **)(lStack_80 + 0x20) = &UNK_1807e4858;
      if (*(longlong *)(lStack_80 + 0x28) != lStack_80 + 0x40) {
        __3_YAXPEAX_Z();
      }
      *(undefined **)(lStack_80 + 0x20) = &UNK_1807c9078;
      __3_YAXPEAX_Z(lStack_80);
    }
    break;
  case 0x40:
    puVar7 = (undefined8 *)FUN_180647970(&lStack_88,param_3);
    puStackX_20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_1806453e0(param_1 + 0x78,&puStackX_20);
    if (puStackX_20 != (undefined8 *)0x0) {
      (**(code **)*puStackX_20)(puStackX_20,1);
    }
    if (lStack_88 != 0) {
      __3_YAXPEAX_Z();
    }
    break;
  case 0x41:
    puVar7 = (undefined8 *)FUN_180647000(&puStack_120,param_3);
    puStackX_20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_1806453e0(param_1 + 0x78,&puStackX_20);
    puStack_150 = puStack_120;
    if (puStackX_20 != (undefined8 *)0x0) {
      (**(code **)*puStackX_20)(puStackX_20,1);
      puStack_150 = puStack_120;
    }
    goto code_r0x00018063f76f;
  case 0x42:
    puVar7 = (undefined8 *)FUN_1806470c0(&puStack_110,param_3);
    puStackX_20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_1806453e0(param_1 + 0x78,&puStackX_20);
    puStack_150 = puStack_110;
    if (puStackX_20 != (undefined8 *)0x0) {
      (**(code **)*puStackX_20)(puStackX_20,1);
      puStack_150 = puStack_110;
    }
    goto code_r0x00018063f76f;
  case 0x43:
    puVar7 = (undefined8 *)FUN_180647180(&lStack_100,param_3);
    puStackX_20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_1806453e0(param_1 + 0x78,&puStackX_20);
    if (puStackX_20 != (undefined8 *)0x0) {
      (**(code **)*puStackX_20)(puStackX_20,1);
    }
    if (lStack_100 != 0) {
      __3_YAXPEAX_Z();
    }
    break;
  case 0x44:
  case 0x78:
    puVar7 = (undefined8 *)FUN_180647240(&lStack_f0,param_3);
    puStackX_20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_1806453e0(param_1 + 0x78,&puStackX_20);
    if (puStackX_20 != (undefined8 *)0x0) {
      (**(code **)*puStackX_20)(puStackX_20,1);
    }
    if (lStack_f0 != 0) {
      __3_YAXPEAX_Z();
    }
    break;
  case 0x45:
    puVar7 = (undefined8 *)FUN_180647600(&lStack_118,param_3);
    puStackX_20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_1806453e0(param_1 + 0x78,&puStackX_20);
    if (puStackX_20 != (undefined8 *)0x0) {
      (**(code **)*puStackX_20)(puStackX_20,1);
    }
    if (lStack_118 != 0) {
      __3_YAXPEAX_Z();
    }
    break;
  case 0x46:
    puVar7 = (undefined8 *)FUN_1806475a0(&lStack_128,param_3);
    puStackX_20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_1806453e0(param_1 + 0x78,&puStackX_20);
    if (puStackX_20 != (undefined8 *)0x0) {
      (**(code **)*puStackX_20)(puStackX_20,1);
    }
    if (lStack_128 != 0) {
      __3_YAXPEAX_Z();
    }
    break;
  case 0x48:
    puVar7 = (undefined8 *)FUN_180647360(&lStack_60,param_3);
    puStackX_20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_1806453e0(param_1 + 0x78,&puStackX_20);
    if (puStackX_20 != (undefined8 *)0x0) {
      (**(code **)*puStackX_20)(puStackX_20,1);
    }
    if (lStack_60 != 0) {
      __3_YAXPEAX_Z();
    }
    break;
  case 0x49:
    puVar7 = (undefined8 *)FUN_1806473c0(&lStack_d0,param_3);
    puStackX_20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_1806453e0(param_1 + 0x78,&puStackX_20);
    if (puStackX_20 != (undefined8 *)0x0) {
      (**(code **)*puStackX_20)(puStackX_20,1);
    }
    if (lStack_d0 != 0) {
      __3_YAXPEAX_Z();
    }
    break;
  case 0x4c:
    puVar7 = (undefined8 *)FUN_180646e80(&puStack_140,param_3);
    puStackX_20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_1806453e0(param_1 + 0x78,&puStackX_20);
    puStack_150 = puStack_140;
    if (puStackX_20 != (undefined8 *)0x0) {
      (**(code **)*puStackX_20)(puStackX_20,1);
      puStack_150 = puStack_140;
    }
    goto code_r0x00018063f76f;
  case 0x4d:
    puVar7 = (undefined8 *)FUN_180647420(&lStack_160,param_3);
    puStackX_20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_1806453e0(param_1 + 0x78,&puStackX_20);
    if (puStackX_20 != (undefined8 *)0x0) {
      (**(code **)*puStackX_20)(puStackX_20,1);
    }
    if (lStack_160 != 0) {
      __3_YAXPEAX_Z();
    }
    break;
  case 0x50:
    puVar7 = (undefined8 *)FUN_180647850(&lStack_b8,param_3);
    puStackX_20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_1806453e0(param_1 + 0x78,&puStackX_20);
    if (puStackX_20 != (undefined8 *)0x0) {
      (**(code **)*puStackX_20)(puStackX_20,1);
    }
    if (lStack_b8 != 0) {
      __3_YAXPEAX_Z();
    }
    break;
  case 0x52:
    puVar7 = (undefined8 *)FUN_180647720(&lStack_e8,param_3);
    puStackX_20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_1806453e0(param_1 + 0x78,&puStackX_20);
    if (puStackX_20 != (undefined8 *)0x0) {
      (**(code **)*puStackX_20)(puStackX_20,1);
    }
    if (lStack_e8 != 0) {
      __3_YAXPEAX_Z();
    }
    break;
  case 0x53:
    puVar7 = (undefined8 *)FUN_180647480(&lStack_158,param_3);
    puStackX_20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_1806453e0(param_1 + 0x78,&puStackX_20);
    if (puStackX_20 != (undefined8 *)0x0) {
      (**(code **)*puStackX_20)(puStackX_20,1);
    }
    if (lStack_158 != 0) {
      __3_YAXPEAX_Z();
    }
    break;
  case 0x54:
  case 0x58:
    puVar7 = (undefined8 *)FUN_180647780(&lStack_d8,param_3);
    puStackX_20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_1806453e0(param_1 + 0x78,&puStackX_20);
    if (puStackX_20 != (undefined8 *)0x0) {
      (**(code **)*puStackX_20)(puStackX_20,1);
    }
    if (lStack_d8 != 0) {
      __3_YAXPEAX_Z();
    }
    break;
  case 0x59:
    puVar7 = (undefined8 *)FUN_1806471e0(&lStack_50,param_3);
    puStackX_20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_1806453e0(param_1 + 0x78,&puStackX_20);
    if (puStackX_20 != (undefined8 *)0x0) {
      (**(code **)*puStackX_20)(puStackX_20,1);
    }
    if (lStack_50 != 0) {
      __3_YAXPEAX_Z();
    }
    break;
  case 0x5e:
    puVar7 = (undefined8 *)FUN_1806478b0(&lStack_a8,param_3);
    puStackX_20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_1806453e0(param_1 + 0x78,&puStackX_20);
    if (puStackX_20 != (undefined8 *)0x0) {
      (**(code **)*puStackX_20)(puStackX_20,1);
    }
    if (lStack_a8 != 0) {
      __3_YAXPEAX_Z();
    }
    break;
  case 0x61:
    puVar7 = (undefined8 *)FUN_180646fa0(&puStack_b0,param_3);
    puStackX_20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_1806453e0(param_1 + 0x78,&puStackX_20);
    puStack_150 = puStack_b0;
    if (puStackX_20 != (undefined8 *)0x0) {
      (**(code **)*puStackX_20)(puStackX_20,1);
      puStack_150 = puStack_b0;
    }
    goto code_r0x00018063f76f;
  case 0x62:
  case 0x68:
    puVar7 = (undefined8 *)FUN_180647060(&puStack_70,param_3);
    puStackX_20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_1806453e0(param_1 + 0x78,&puStackX_20);
    puStack_150 = puStack_70;
    if (puStackX_20 != (undefined8 *)0x0) {
      (**(code **)*puStackX_20)(puStackX_20,1);
      puStack_150 = puStack_70;
    }
    goto code_r0x00018063f76f;
  case 99:
    puVar7 = (undefined8 *)FUN_180647120(&lStack_a0,param_3);
    puStackX_20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_1806453e0(param_1 + 0x78,&puStackX_20);
    if (puStackX_20 != (undefined8 *)0x0) {
      (**(code **)*puStackX_20)(puStackX_20,1);
    }
    if (lStack_a0 != 0) {
      __3_YAXPEAX_Z();
    }
    break;
  case 100:
    puVar7 = (undefined8 *)FUN_180647300(&lStack_e0,param_3);
    puStackX_20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_1806453e0(param_1 + 0x78,&puStackX_20);
    if (puStackX_20 != (undefined8 *)0x0) {
      (**(code **)*puStackX_20)(puStackX_20,1);
    }
    if (lStack_e0 != 0) {
      __3_YAXPEAX_Z();
    }
    break;
  case 0x65:
    puVar7 = (undefined8 *)FUN_1806474e0(&lStack_148,param_3);
    puStackX_20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_1806453e0(param_1 + 0x78,&puStackX_20);
    if (puStackX_20 != (undefined8 *)0x0) {
      (**(code **)*puStackX_20)(puStackX_20,1);
    }
    if (lStack_148 != 0) {
      __3_YAXPEAX_Z();
    }
    break;
  case 0x66:
    puVar7 = (undefined8 *)FUN_180647540(&lStack_138,param_3);
    puStackX_20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_1806453e0(param_1 + 0x78,&puStackX_20);
    if (puStackX_20 != (undefined8 *)0x0) {
      (**(code **)*puStackX_20)(puStackX_20,1);
    }
    if (lStack_138 != 0) {
      __3_YAXPEAX_Z();
    }
    break;
  case 0x6c:
    puVar7 = (undefined8 *)FUN_180646e20(&puStack_c0,param_3);
    puStackX_20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_1806453e0(param_1 + 0x78,&puStackX_20);
    puStack_150 = puStack_c0;
    if (puStackX_20 != (undefined8 *)0x0) {
      (**(code **)*puStackX_20)(puStackX_20,1);
      puStack_150 = puStack_c0;
    }
    goto code_r0x00018063f76f;
  case 0x6d:
    puVar7 = (undefined8 *)FUN_1806472a0(&lStack_90,param_3);
    puStackX_20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_1806453e0(param_1 + 0x78,&puStackX_20);
    if (puStackX_20 != (undefined8 *)0x0) {
      (**(code **)*puStackX_20)(puStackX_20,1);
    }
    if (lStack_90 != 0) {
      __3_YAXPEAX_Z();
    }
    break;
  case 0x6e:
    puVar7 = (undefined8 *)FUN_180646dc0(&puStack_150,param_3);
    puStackX_20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_1806453e0(param_1 + 0x78,&puStackX_20);
    if (puStackX_20 != (undefined8 *)0x0) {
      (**(code **)*puStackX_20)(puStackX_20,1);
    }
code_r0x00018063f76f:
    if (puStack_150 != (undefined8 *)0x0) {
      (**(code **)*puStack_150)(puStack_150,1);
    }
    break;
  case 0x70:
    puVar7 = (undefined8 *)FUN_180647660(&lStack_108,param_3);
    puStackX_20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_1806453e0(param_1 + 0x78,&puStackX_20);
    if (puStackX_20 != (undefined8 *)0x0) {
      (**(code **)*puStackX_20)(puStackX_20,1);
    }
    if (lStack_108 != 0) {
      __3_YAXPEAX_Z();
    }
    break;
  case 0x72:
    puVar7 = (undefined8 *)FUN_1806476c0(&lStack_f8,param_3);
    puStackX_20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_1806453e0(param_1 + 0x78,&puStackX_20);
    if (puStackX_20 != (undefined8 *)0x0) {
      (**(code **)*puStackX_20)(puStackX_20,1);
    }
    if (lStack_f8 != 0) {
      __3_YAXPEAX_Z();
    }
    break;
  case 0x73:
    puVar7 = (undefined8 *)FUN_1806479d0(&lStack_78,param_3);
    puStackX_20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_1806453e0(param_1 + 0x78,&puStackX_20);
    if (puStackX_20 != (undefined8 *)0x0) {
      (**(code **)*puStackX_20)(puStackX_20,1);
    }
    if (lStack_78 != 0) {
      __3_YAXPEAX_Z();
    }
    break;
  case 0x74:
    puVar7 = (undefined8 *)FUN_180646ee0(alStack_40,param_3);
    puStackX_20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_1806453e0(param_1 + 0x78,&puStackX_20);
    if (puStackX_20 != (undefined8 *)0x0) {
      (**(code **)*puStackX_20)(puStackX_20,1);
    }
    if (alStack_40[0] != 0) {
      __3_YAXPEAX_Z();
    }
    break;
  case 0x76:
    puVar7 = (undefined8 *)FUN_180646f40(&lStack_130,param_3);
    puStackX_20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_1806453e0(param_1 + 0x78,&puStackX_20);
    if (puStackX_20 != (undefined8 *)0x0) {
      (**(code **)*puStackX_20)(puStackX_20,1);
    }
    if (lStack_130 != 0) {
      __3_YAXPEAX_Z();
    }
    break;
  case 0x7a:
    puVar7 = (undefined8 *)FUN_1806477e0(&lStack_c8,param_3);
    puStackX_20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_1806453e0(param_1 + 0x78,&puStackX_20);
    if (puStackX_20 != (undefined8 *)0x0) {
      (**(code **)*puStackX_20)(puStackX_20,1);
    }
    if (lStack_c8 != 0) {
      __3_YAXPEAX_Z();
    }
  }
  return;
}

