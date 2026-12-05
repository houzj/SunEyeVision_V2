
void FUN_180158ed0(longlong param_1,undefined1 param_2,undefined8 param_3)

{
  ulonglong uVar1;
  undefined8 **ppuVar2;
  undefined8 **ppuVar3;
  undefined8 *puVar4;
  undefined8 uVar5;
  code *pcVar6;
  undefined8 *puVar7;
  undefined8 *puVar8;
  undefined1 local_res10 [16];
  undefined8 *local_res20;
  undefined8 *local_168;
  void *local_160;
  void *local_158;
  undefined8 *local_150;
  void *local_148;
  undefined8 *local_140;
  void *local_138;
  void *local_130;
  void *local_128;
  undefined8 *local_120;
  void *local_118;
  undefined8 *local_110;
  void *local_108;
  void *local_100;
  void *local_f8;
  void *local_f0;
  void *local_e8;
  void *local_e0;
  void *local_d8;
  void *local_d0;
  void *local_c8;
  undefined8 *local_c0;
  void *local_b8;
  undefined8 *local_b0;
  void *local_a8;
  void *local_a0;
  void *local_98;
  void *local_90;
  void *local_88;
  void *local_80;
  void *local_78;
  undefined8 *local_70;
  void *local_68;
  void *local_60;
  void *local_58;
  void *local_50;
  void *local_48;
  void *local_40;
  undefined8 local_38;
  
  local_38 = 0xfffffffffffffffe;
  switch(param_2) {
  case 0x21:
    puVar7 = (undefined8 *)FUN_180158c90(&local_58,param_3);
    local_res20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_18015a2c0(param_1 + 0x78,&local_res20);
    if (local_res20 != (undefined8 *)0x0) {
      (**(code **)*local_res20)(local_res20,1);
    }
    if (local_58 != (void *)0x0) {
      operator_delete(local_58);
    }
    break;
  default:
    FUN_18015a050(&local_168);
    puVar7 = local_168;
    if (-local_168[5] - 1 < 2) {
      std::_Xlength_error("string too long");
      pcVar6 = (code *)swi(3);
      (*pcVar6)();
      return;
    }
    uVar1 = local_168[5] + 1;
    if (uVar1 == 0xffffffffffffffff) {
      std::_Xlength_error("string too long");
      pcVar6 = (code *)swi(3);
      (*pcVar6)();
      return;
    }
    if ((ulonglong)local_168[6] < uVar1) {
      FUN_180006770(local_168 + 3,uVar1);
    }
    else if (uVar1 == 0) {
      local_168[5] = 0;
      if ((ulonglong)local_168[6] < 0x10) {
        puVar8 = local_168 + 3;
      }
      else {
        puVar8 = (undefined8 *)local_168[3];
      }
      *(undefined1 *)puVar8 = 0;
    }
    if (uVar1 != 0) {
      if ((ulonglong)local_168[6] < 0x10) {
        puVar8 = local_168 + 3;
      }
      else {
        puVar8 = (undefined8 *)local_168[3];
      }
      *(undefined1 *)((longlong)puVar8 + local_168[5]) = 0x25;
      local_168[5] = uVar1;
      if ((ulonglong)local_168[6] < 0x10) {
        puVar8 = local_168 + 3;
      }
      else {
        puVar8 = (undefined8 *)local_168[3];
      }
      *(undefined1 *)((longlong)puVar8 + uVar1) = 0;
    }
    FUN_18003b480(local_168 + 3,1,param_2);
    local_168 = (undefined8 *)0x0;
    local_res20 = puVar7;
    ppuVar2 = *(undefined8 ***)(param_1 + 0x80);
    puVar8 = puVar7;
    if ((&local_res20 < ppuVar2) &&
       (ppuVar3 = *(undefined8 ***)(param_1 + 0x78), ppuVar3 <= &local_res20)) {
      if (ppuVar2 == *(undefined8 ***)(param_1 + 0x88)) {
        FUN_18015a230(param_1 + 0x78);
      }
      puVar7 = (undefined8 *)
               (*(longlong *)(param_1 + 0x78) +
               ((longlong)&local_res20 - (longlong)ppuVar3 >> 3) * 8);
      puVar4 = *(undefined8 **)(param_1 + 0x80);
      if (puVar4 != (undefined8 *)0x0) {
        uVar5 = *puVar7;
        *puVar7 = 0;
        *puVar4 = uVar5;
        puVar8 = local_res20;
      }
    }
    else {
      if (ppuVar2 == *(undefined8 ***)(param_1 + 0x88)) {
        FUN_18015a230(param_1 + 0x78);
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
    puVar7 = (undefined8 *)FUN_180158b80(&local_68,param_3);
    local_res20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_18015a2c0(param_1 + 0x78,&local_res20);
    if (local_res20 != (undefined8 *)0x0) {
      (**(code **)*local_res20)(local_res20,1);
    }
    if (local_68 != (void *)0x0) {
      operator_delete(local_68);
    }
    break;
  case 0x24:
    puVar7 = (undefined8 *)FUN_1801586b0(&local_98,param_3);
    local_res20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_18015a2c0(param_1 + 0x78,&local_res20);
    if (local_res20 != (undefined8 *)0x0) {
      (**(code **)*local_res20)(local_res20,1);
    }
    if (local_98 != (void *)0x0) {
      operator_delete(local_98);
    }
    break;
  case 0x25:
    local_res10[0] = 0x25;
    puVar7 = (undefined8 *)FUN_180158e60(&local_48,local_res10);
    local_res20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_18015a2c0(param_1 + 0x78,&local_res20);
    if (local_res20 != (undefined8 *)0x0) {
      (**(code **)*local_res20)(local_res20,1);
    }
    if (local_48 != (void *)0x0) {
      operator_delete(local_48);
    }
    break;
  case 0x2b:
    puVar7 = (undefined8 *)FUN_1801487c0(&local_80,param_3);
    local_res20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_18015a2c0(param_1 + 0x78,&local_res20);
    if (local_res20 != (undefined8 *)0x0) {
      (**(code **)*local_res20)(local_res20,1);
    }
    if (local_80 != (void *)0x0) {
      *(undefined ***)((longlong)local_80 + 0x20) =
           fmt::v5::basic_memory_buffer<char,128,std::allocator<char>_>::vftable;
      if (*(void **)((longlong)local_80 + 0x28) != (void *)((longlong)local_80 + 0x40)) {
        operator_delete(*(void **)((longlong)local_80 + 0x28));
      }
      *(undefined ***)((longlong)local_80 + 0x20) = fmt::v5::internal::basic_buffer<char>::vftable;
      operator_delete(local_80);
    }
    break;
  case 0x40:
    puVar7 = (undefined8 *)FUN_1801588a0(&local_88,param_3);
    local_res20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_18015a2c0(param_1 + 0x78,&local_res20);
    if (local_res20 != (undefined8 *)0x0) {
      (**(code **)*local_res20)(local_res20,1);
    }
    if (local_88 != (void *)0x0) {
      operator_delete(local_88);
    }
    break;
  case 0x41:
    puVar7 = (undefined8 *)FUN_180156390(&local_120,param_3);
    local_res20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_18015a2c0(param_1 + 0x78,&local_res20);
    local_150 = local_120;
    if (local_res20 != (undefined8 *)0x0) {
      (**(code **)*local_res20)(local_res20,1);
      local_150 = local_120;
    }
    goto LAB_180158fff;
  case 0x42:
    puVar7 = (undefined8 *)FUN_180156590(&local_110,param_3);
    local_res20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_18015a2c0(param_1 + 0x78,&local_res20);
    local_150 = local_110;
    if (local_res20 != (undefined8 *)0x0) {
      (**(code **)*local_res20)(local_res20,1);
      local_150 = local_110;
    }
    goto LAB_180158fff;
  case 0x43:
    puVar7 = (undefined8 *)FUN_1801568d0(&local_100,param_3);
    local_res20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_18015a2c0(param_1 + 0x78,&local_res20);
    if (local_res20 != (undefined8 *)0x0) {
      (**(code **)*local_res20)(local_res20,1);
    }
    if (local_100 != (void *)0x0) {
      operator_delete(local_100);
    }
    break;
  case 0x44:
  case 0x78:
    puVar7 = (undefined8 *)FUN_180156ae0(&local_f0,param_3);
    local_res20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_18015a2c0(param_1 + 0x78,&local_res20);
    if (local_res20 != (undefined8 *)0x0) {
      (**(code **)*local_res20)(local_res20,1);
    }
    if (local_f0 != (void *)0x0) {
      operator_delete(local_f0);
    }
    break;
  case 0x45:
    puVar7 = (undefined8 *)FUN_180157680(&local_118,param_3);
    local_res20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_18015a2c0(param_1 + 0x78,&local_res20);
    if (local_res20 != (undefined8 *)0x0) {
      (**(code **)*local_res20)(local_res20,1);
    }
    if (local_118 != (void *)0x0) {
      operator_delete(local_118);
    }
    break;
  case 0x46:
    puVar7 = (undefined8 *)FUN_1801574d0(&local_128,param_3);
    local_res20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_18015a2c0(param_1 + 0x78,&local_res20);
    if (local_res20 != (undefined8 *)0x0) {
      (**(code **)*local_res20)(local_res20,1);
    }
    if (local_128 != (void *)0x0) {
      operator_delete(local_128);
    }
    break;
  case 0x48:
    puVar7 = (undefined8 *)FUN_180156d50(&local_60,param_3);
    local_res20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_18015a2c0(param_1 + 0x78,&local_res20);
    if (local_res20 != (undefined8 *)0x0) {
      (**(code **)*local_res20)(local_res20,1);
    }
    if (local_60 != (void *)0x0) {
      operator_delete(local_60);
    }
    break;
  case 0x49:
    puVar7 = (undefined8 *)FUN_180156e20(&local_d0,param_3);
    local_res20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_18015a2c0(param_1 + 0x78,&local_res20);
    if (local_res20 != (undefined8 *)0x0) {
      (**(code **)*local_res20)(local_res20,1);
    }
    if (local_d0 != (void *)0x0) {
      operator_delete(local_d0);
    }
    break;
  case 0x4c:
    puVar7 = (undefined8 *)FUN_180155f60(&local_140,param_3);
    local_res20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_18015a2c0(param_1 + 0x78,&local_res20);
    local_150 = local_140;
    if (local_res20 != (undefined8 *)0x0) {
      (**(code **)*local_res20)(local_res20,1);
      local_150 = local_140;
    }
    goto LAB_180158fff;
  case 0x4d:
    puVar7 = (undefined8 *)FUN_180156ef0(&local_160,param_3);
    local_res20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_18015a2c0(param_1 + 0x78,&local_res20);
    if (local_res20 != (undefined8 *)0x0) {
      (**(code **)*local_res20)(local_res20,1);
    }
    if (local_160 != (void *)0x0) {
      operator_delete(local_160);
    }
    break;
  case 0x50:
    puVar7 = (undefined8 *)FUN_1801585d0(&local_b8,param_3);
    local_res20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_18015a2c0(param_1 + 0x78,&local_res20);
    if (local_res20 != (undefined8 *)0x0) {
      (**(code **)*local_res20)(local_res20,1);
    }
    if (local_b8 != (void *)0x0) {
      operator_delete(local_b8);
    }
    break;
  case 0x52:
    puVar7 = (undefined8 *)FUN_180157a20(&local_e8,param_3);
    local_res20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_18015a2c0(param_1 + 0x78,&local_res20);
    if (local_res20 != (undefined8 *)0x0) {
      (**(code **)*local_res20)(local_res20,1);
    }
    if (local_e8 != (void *)0x0) {
      operator_delete(local_e8);
    }
    break;
  case 0x53:
    puVar7 = (undefined8 *)FUN_180156fc0(&local_158,param_3);
    local_res20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_18015a2c0(param_1 + 0x78,&local_res20);
    if (local_res20 != (undefined8 *)0x0) {
      (**(code **)*local_res20)(local_res20,1);
    }
    if (local_158 != (void *)0x0) {
      operator_delete(local_158);
    }
    break;
  case 0x54:
  case 0x58:
    puVar7 = (undefined8 *)FUN_180157b50(&local_d8,param_3);
    local_res20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_18015a2c0(param_1 + 0x78,&local_res20);
    if (local_res20 != (undefined8 *)0x0) {
      (**(code **)*local_res20)(local_res20,1);
    }
    if (local_d8 != (void *)0x0) {
      operator_delete(local_d8);
    }
    break;
  case 0x59:
    puVar7 = (undefined8 *)FUN_1801569a0(&local_50,param_3);
    local_res20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_18015a2c0(param_1 + 0x78,&local_res20);
    if (local_res20 != (undefined8 *)0x0) {
      (**(code **)*local_res20)(local_res20,1);
    }
    if (local_50 != (void *)0x0) {
      operator_delete(local_50);
    }
    break;
  case 0x5e:
    puVar7 = (undefined8 *)FUN_180158640(&local_a8,param_3);
    local_res20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_18015a2c0(param_1 + 0x78,&local_res20);
    if (local_res20 != (undefined8 *)0x0) {
      (**(code **)*local_res20)(local_res20,1);
    }
    if (local_a8 != (void *)0x0) {
      operator_delete(local_a8);
    }
    break;
  case 0x61:
    puVar7 = (undefined8 *)FUN_180156290(&local_b0,param_3);
    local_res20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_18015a2c0(param_1 + 0x78,&local_res20);
    local_150 = local_b0;
    if (local_res20 != (undefined8 *)0x0) {
      (**(code **)*local_res20)(local_res20,1);
      local_150 = local_b0;
    }
    goto LAB_180158fff;
  case 0x62:
  case 0x68:
    puVar7 = (undefined8 *)FUN_180156490(&local_70,param_3);
    local_res20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_18015a2c0(param_1 + 0x78,&local_res20);
    local_150 = local_70;
    if (local_res20 != (undefined8 *)0x0) {
      (**(code **)*local_res20)(local_res20,1);
      local_150 = local_70;
    }
    goto LAB_180158fff;
  case 99:
    puVar7 = (undefined8 *)FUN_1801567f0(&local_a0,param_3);
    local_res20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_18015a2c0(param_1 + 0x78,&local_res20);
    if (local_res20 != (undefined8 *)0x0) {
      (**(code **)*local_res20)(local_res20,1);
    }
    if (local_a0 != (void *)0x0) {
      operator_delete(local_a0);
    }
    break;
  case 100:
    puVar7 = (undefined8 *)FUN_180156c80(&local_e0,param_3);
    local_res20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_18015a2c0(param_1 + 0x78,&local_res20);
    if (local_res20 != (undefined8 *)0x0) {
      (**(code **)*local_res20)(local_res20,1);
    }
    if (local_e0 != (void *)0x0) {
      operator_delete(local_e0);
    }
    break;
  case 0x65:
    puVar7 = (undefined8 *)FUN_180157170(&local_148,param_3);
    local_res20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_18015a2c0(param_1 + 0x78,&local_res20);
    if (local_res20 != (undefined8 *)0x0) {
      (**(code **)*local_res20)(local_res20,1);
    }
    if (local_148 != (void *)0x0) {
      operator_delete(local_148);
    }
    break;
  case 0x66:
    puVar7 = (undefined8 *)FUN_1801572a0(&local_138,param_3);
    local_res20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_18015a2c0(param_1 + 0x78,&local_res20);
    if (local_res20 != (undefined8 *)0x0) {
      (**(code **)*local_res20)(local_res20,1);
    }
    if (local_138 != (void *)0x0) {
      operator_delete(local_138);
    }
    break;
  case 0x6c:
    puVar7 = (undefined8 *)FUN_180155e60(&local_c0,param_3);
    local_res20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_18015a2c0(param_1 + 0x78,&local_res20);
    local_150 = local_c0;
    if (local_res20 != (undefined8 *)0x0) {
      (**(code **)*local_res20)(local_res20,1);
      local_150 = local_c0;
    }
    goto LAB_180158fff;
  case 0x6d:
    puVar7 = (undefined8 *)FUN_180156bb0(&local_90,param_3);
    local_res20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_18015a2c0(param_1 + 0x78,&local_res20);
    if (local_res20 != (undefined8 *)0x0) {
      (**(code **)*local_res20)(local_res20,1);
    }
    if (local_90 != (void *)0x0) {
      operator_delete(local_90);
    }
    break;
  case 0x6e:
    puVar7 = (undefined8 *)FUN_180155d20(&local_150,param_3);
    local_res20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_18015a2c0(param_1 + 0x78,&local_res20);
    if (local_res20 != (undefined8 *)0x0) {
      (**(code **)*local_res20)(local_res20,1);
    }
LAB_180158fff:
    if (local_150 != (undefined8 *)0x0) {
      (**(code **)*local_150)(local_150,1);
    }
    break;
  case 0x70:
    puVar7 = (undefined8 *)FUN_180157780(&local_108,param_3);
    local_res20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_18015a2c0(param_1 + 0x78,&local_res20);
    if (local_res20 != (undefined8 *)0x0) {
      (**(code **)*local_res20)(local_res20,1);
    }
    if (local_108 != (void *)0x0) {
      operator_delete(local_108);
    }
    break;
  case 0x72:
    puVar7 = (undefined8 *)FUN_180157920(&local_f8,param_3);
    local_res20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_18015a2c0(param_1 + 0x78,&local_res20);
    if (local_res20 != (undefined8 *)0x0) {
      (**(code **)*local_res20)(local_res20,1);
    }
    if (local_f8 != (void *)0x0) {
      operator_delete(local_f8);
    }
    break;
  case 0x73:
    puVar7 = (undefined8 *)FUN_1801589b0(&local_78,param_3);
    local_res20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_18015a2c0(param_1 + 0x78,&local_res20);
    if (local_res20 != (undefined8 *)0x0) {
      (**(code **)*local_res20)(local_res20,1);
    }
    if (local_78 != (void *)0x0) {
      operator_delete(local_78);
    }
    break;
  case 0x74:
    puVar7 = (undefined8 *)FUN_180156070(&local_40,param_3);
    local_res20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_18015a2c0(param_1 + 0x78,&local_res20);
    if (local_res20 != (undefined8 *)0x0) {
      (**(code **)*local_res20)(local_res20,1);
    }
    if (local_40 != (void *)0x0) {
      operator_delete(local_40);
    }
    break;
  case 0x76:
    puVar7 = (undefined8 *)FUN_180156190(&local_130,param_3);
    local_res20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_18015a2c0(param_1 + 0x78,&local_res20);
    if (local_res20 != (undefined8 *)0x0) {
      (**(code **)*local_res20)(local_res20,1);
    }
    if (local_130 != (void *)0x0) {
      operator_delete(local_130);
    }
    break;
  case 0x7a:
    puVar7 = (undefined8 *)FUN_180158410(&local_c8,param_3);
    local_res20 = (undefined8 *)*puVar7;
    *puVar7 = 0;
    FUN_18015a2c0(param_1 + 0x78,&local_res20);
    if (local_res20 != (undefined8 *)0x0) {
      (**(code **)*local_res20)(local_res20,1);
    }
    if (local_c8 != (void *)0x0) {
      operator_delete(local_c8);
    }
  }
  return;
}

