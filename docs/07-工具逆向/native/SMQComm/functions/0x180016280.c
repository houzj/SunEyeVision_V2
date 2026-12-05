// rea decompile_all
// name: FUN_180016280
// address: 0x180016280
// body: available
// range: 0x180016280-0x180016f79 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180016280(longlong param_1,undefined1 param_2,undefined8 param_3)

{
  undefined8 *puVar1;
  undefined8 **ppuVar2;
  undefined8 **ppuVar3;
  undefined8 *puVar4;
  undefined8 uVar5;
  undefined8 *puVar6;
  undefined1 auStack_198 [32];
  undefined1 local_178 [8];
  undefined8 *local_170;
  void *local_168;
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
  undefined8 *local_c8;
  void *local_c0;
  void *local_b8;
  undefined8 *local_b0;
  void *local_a8;
  void *local_a0;
  void *local_98;
  void *local_90;
  void *local_88;
  void *local_80;
  void *local_78;
  void *local_70;
  void *local_68;
  undefined8 *local_60;
  void *local_58;
  void *local_50;
  void *local_48;
  undefined8 local_40;
  undefined8 *local_38;
  ulonglong local_30;
  
  local_40 = 0xfffffffffffffffe;
  local_30 = DAT_18005c000 ^ (ulonglong)auStack_198;
  switch(param_2) {
  case 0x21:
    puVar6 = (undefined8 *)FUN_18001e0b0(&local_48,param_3);
    local_38 = (undefined8 *)*puVar6;
    *puVar6 = 0;
    FUN_18001b1f0(param_1 + 0x78,&local_38);
    if (local_38 != (undefined8 *)0x0) {
      (**(code **)*local_38)(local_38,1);
    }
    if (local_48 != (void *)0x0) {
      operator_delete(local_48);
    }
    break;
  default:
    local_38 = (undefined8 *)0x0;
    FUN_18001e180(&local_38);
    puVar6 = local_38;
    FUN_18001bc40(local_38 + 3,1,0x25);
    FUN_18001bc40(puVar6 + 3,1,param_2);
    local_38 = (undefined8 *)0x0;
    local_170 = puVar6;
    ppuVar2 = *(undefined8 ***)(param_1 + 0x80);
    if ((&local_170 < ppuVar2) &&
       (ppuVar3 = *(undefined8 ***)(param_1 + 0x78), ppuVar3 <= &local_170)) {
      if (ppuVar2 == *(undefined8 ***)(param_1 + 0x88)) {
        FUN_18001c2b0(param_1 + 0x78);
      }
      puVar1 = (undefined8 *)
               (*(longlong *)(param_1 + 0x78) + ((longlong)&local_170 - (longlong)ppuVar3 >> 3) * 8)
      ;
      puVar4 = *(undefined8 **)(param_1 + 0x80);
      if (puVar4 != (undefined8 *)0x0) {
        uVar5 = *puVar1;
        *puVar1 = 0;
        *puVar4 = uVar5;
        puVar6 = local_170;
      }
    }
    else {
      if (ppuVar2 == *(undefined8 ***)(param_1 + 0x88)) {
        FUN_18001c2b0(param_1 + 0x78);
      }
      if (*(undefined8 **)(param_1 + 0x80) != (undefined8 *)0x0) {
        **(undefined8 **)(param_1 + 0x80) = puVar6;
        puVar6 = (undefined8 *)0x0;
      }
    }
    *(longlong *)(param_1 + 0x80) = *(longlong *)(param_1 + 0x80) + 8;
    if (puVar6 != (undefined8 *)0x0) {
      (**(code **)*puVar6)(puVar6,1);
    }
    break;
  case 0x23:
    puVar6 = (undefined8 *)FUN_18001e050(&local_58,param_3);
    local_38 = (undefined8 *)*puVar6;
    *puVar6 = 0;
    FUN_18001b1f0(param_1 + 0x78,&local_38);
    if (local_38 != (undefined8 *)0x0) {
      (**(code **)*local_38)(local_38,1);
    }
    if (local_58 != (void *)0x0) {
      operator_delete(local_58);
    }
    break;
  case 0x24:
    puVar6 = (undefined8 *)FUN_18001df30(&local_88,param_3);
    local_38 = (undefined8 *)*puVar6;
    *puVar6 = 0;
    FUN_18001b1f0(param_1 + 0x78,&local_38);
    if (local_38 != (undefined8 *)0x0) {
      (**(code **)*local_38)(local_38,1);
    }
    if (local_88 != (void *)0x0) {
      operator_delete(local_88);
    }
    break;
  case 0x25:
    local_178[0] = 0x25;
    puVar6 = (undefined8 *)FUN_18001e110(&local_c0,local_178);
    local_38 = (undefined8 *)*puVar6;
    *puVar6 = 0;
    FUN_18001b1f0(param_1 + 0x78,&local_38);
    if (local_38 != (undefined8 *)0x0) {
      (**(code **)*local_38)(local_38,1);
    }
    if (local_c0 != (void *)0x0) {
      operator_delete(local_c0);
    }
    break;
  case 0x2b:
    puVar6 = (undefined8 *)FUN_18001d240(&local_d0,param_3);
    local_38 = (undefined8 *)*puVar6;
    *puVar6 = 0;
    FUN_18001b1f0(param_1 + 0x78,&local_38);
    if (local_38 != (undefined8 *)0x0) {
      (**(code **)*local_38)(local_38,1);
    }
    if (local_d0 != (void *)0x0) {
      *(undefined ***)((longlong)local_d0 + 0x20) =
           fmt::v5::basic_memory_buffer<char,128,std::allocator<char>_>::vftable;
      if (*(void **)((longlong)local_d0 + 0x28) != (void *)((longlong)local_d0 + 0x40)) {
        operator_delete(*(void **)((longlong)local_d0 + 0x28));
      }
      *(undefined ***)((longlong)local_d0 + 0x20) = fmt::v5::internal::basic_buffer<char>::vftable;
      operator_delete(local_d0);
    }
    break;
  case 0x40:
    puVar6 = (undefined8 *)FUN_18001df90(&local_78,param_3);
    local_38 = (undefined8 *)*puVar6;
    *puVar6 = 0;
    FUN_18001b1f0(param_1 + 0x78,&local_38);
    if (local_38 != (undefined8 *)0x0) {
      (**(code **)*local_38)(local_38,1);
    }
    if (local_78 != (void *)0x0) {
      operator_delete(local_78);
    }
    break;
  case 0x41:
    puVar6 = (undefined8 *)FUN_18001d620(&local_120,param_3);
    local_38 = (undefined8 *)*puVar6;
    *puVar6 = 0;
    FUN_18001b1f0(param_1 + 0x78,&local_38);
    local_150 = local_120;
    if (local_38 != (undefined8 *)0x0) {
      (**(code **)*local_38)(local_38,1);
      local_150 = local_120;
    }
    goto LAB_180016394;
  case 0x42:
    puVar6 = (undefined8 *)FUN_18001d6e0(&local_110,param_3);
    local_38 = (undefined8 *)*puVar6;
    *puVar6 = 0;
    FUN_18001b1f0(param_1 + 0x78,&local_38);
    local_150 = local_110;
    if (local_38 != (undefined8 *)0x0) {
      (**(code **)*local_38)(local_38,1);
      local_150 = local_110;
    }
    goto LAB_180016394;
  case 0x43:
    puVar6 = (undefined8 *)FUN_18001d7a0(&local_100,param_3);
    local_38 = (undefined8 *)*puVar6;
    *puVar6 = 0;
    FUN_18001b1f0(param_1 + 0x78,&local_38);
    if (local_38 != (undefined8 *)0x0) {
      (**(code **)*local_38)(local_38,1);
    }
    if (local_100 != (void *)0x0) {
      operator_delete(local_100);
    }
    break;
  case 0x44:
  case 0x78:
    puVar6 = (undefined8 *)FUN_18001d860(&local_f0,param_3);
    local_38 = (undefined8 *)*puVar6;
    *puVar6 = 0;
    FUN_18001b1f0(param_1 + 0x78,&local_38);
    if (local_38 != (undefined8 *)0x0) {
      (**(code **)*local_38)(local_38,1);
    }
    if (local_f0 != (void *)0x0) {
      operator_delete(local_f0);
    }
    break;
  case 0x45:
    puVar6 = (undefined8 *)FUN_18001dc20(&local_118,param_3);
    local_38 = (undefined8 *)*puVar6;
    *puVar6 = 0;
    FUN_18001b1f0(param_1 + 0x78,&local_38);
    if (local_38 != (undefined8 *)0x0) {
      (**(code **)*local_38)(local_38,1);
    }
    if (local_118 != (void *)0x0) {
      operator_delete(local_118);
    }
    break;
  case 0x46:
    puVar6 = (undefined8 *)FUN_18001dbc0(&local_128,param_3);
    local_38 = (undefined8 *)*puVar6;
    *puVar6 = 0;
    FUN_18001b1f0(param_1 + 0x78,&local_38);
    if (local_38 != (undefined8 *)0x0) {
      (**(code **)*local_38)(local_38,1);
    }
    if (local_128 != (void *)0x0) {
      operator_delete(local_128);
    }
    break;
  case 0x48:
    puVar6 = (undefined8 *)FUN_18001d980(&local_50,param_3);
    local_38 = (undefined8 *)*puVar6;
    *puVar6 = 0;
    FUN_18001b1f0(param_1 + 0x78,&local_38);
    if (local_38 != (undefined8 *)0x0) {
      (**(code **)*local_38)(local_38,1);
    }
    if (local_50 != (void *)0x0) {
      operator_delete(local_50);
    }
    break;
  case 0x49:
    puVar6 = (undefined8 *)FUN_18001d9e0(&local_168,param_3);
    local_38 = (undefined8 *)*puVar6;
    *puVar6 = 0;
    FUN_18001b1f0(param_1 + 0x78,&local_38);
    if (local_38 != (undefined8 *)0x0) {
      (**(code **)*local_38)(local_38,1);
    }
    if (local_168 != (void *)0x0) {
      operator_delete(local_168);
    }
    break;
  case 0x4c:
    puVar6 = (undefined8 *)FUN_18001d4a0(&local_140,param_3);
    local_38 = (undefined8 *)*puVar6;
    *puVar6 = 0;
    FUN_18001b1f0(param_1 + 0x78,&local_38);
    local_150 = local_140;
    if (local_38 != (undefined8 *)0x0) {
      (**(code **)*local_38)(local_38,1);
      local_150 = local_140;
    }
    goto LAB_180016394;
  case 0x4d:
    puVar6 = (undefined8 *)FUN_18001da40(&local_160,param_3);
    local_38 = (undefined8 *)*puVar6;
    *puVar6 = 0;
    FUN_18001b1f0(param_1 + 0x78,&local_38);
    if (local_38 != (undefined8 *)0x0) {
      (**(code **)*local_38)(local_38,1);
    }
    if (local_160 != (void *)0x0) {
      operator_delete(local_160);
    }
    break;
  case 0x50:
    puVar6 = (undefined8 *)FUN_18001de70(&local_a8,param_3);
    local_38 = (undefined8 *)*puVar6;
    *puVar6 = 0;
    FUN_18001b1f0(param_1 + 0x78,&local_38);
    if (local_38 != (undefined8 *)0x0) {
      (**(code **)*local_38)(local_38,1);
    }
    if (local_a8 != (void *)0x0) {
      operator_delete(local_a8);
    }
    break;
  case 0x52:
    puVar6 = (undefined8 *)FUN_18001dd40(&local_e8,param_3);
    local_38 = (undefined8 *)*puVar6;
    *puVar6 = 0;
    FUN_18001b1f0(param_1 + 0x78,&local_38);
    if (local_38 != (undefined8 *)0x0) {
      (**(code **)*local_38)(local_38,1);
    }
    if (local_e8 != (void *)0x0) {
      operator_delete(local_e8);
    }
    break;
  case 0x53:
    puVar6 = (undefined8 *)FUN_18001daa0(&local_158,param_3);
    local_38 = (undefined8 *)*puVar6;
    *puVar6 = 0;
    FUN_18001b1f0(param_1 + 0x78,&local_38);
    if (local_38 != (undefined8 *)0x0) {
      (**(code **)*local_38)(local_38,1);
    }
    if (local_158 != (void *)0x0) {
      operator_delete(local_158);
    }
    break;
  case 0x54:
  case 0x58:
    puVar6 = (undefined8 *)FUN_18001dda0(&local_d8,param_3);
    local_38 = (undefined8 *)*puVar6;
    *puVar6 = 0;
    FUN_18001b1f0(param_1 + 0x78,&local_38);
    if (local_38 != (undefined8 *)0x0) {
      (**(code **)*local_38)(local_38,1);
    }
    if (local_d8 != (void *)0x0) {
      operator_delete(local_d8);
    }
    break;
  case 0x59:
    puVar6 = (undefined8 *)FUN_18001d800(&local_70,param_3);
    local_38 = (undefined8 *)*puVar6;
    *puVar6 = 0;
    FUN_18001b1f0(param_1 + 0x78,&local_38);
    if (local_38 != (undefined8 *)0x0) {
      (**(code **)*local_38)(local_38,1);
    }
    if (local_70 != (void *)0x0) {
      operator_delete(local_70);
    }
    break;
  case 0x5e:
    puVar6 = (undefined8 *)FUN_18001ded0(&local_98,param_3);
    local_38 = (undefined8 *)*puVar6;
    *puVar6 = 0;
    FUN_18001b1f0(param_1 + 0x78,&local_38);
    if (local_38 != (undefined8 *)0x0) {
      (**(code **)*local_38)(local_38,1);
    }
    if (local_98 != (void *)0x0) {
      operator_delete(local_98);
    }
    break;
  case 0x61:
    puVar6 = (undefined8 *)FUN_18001d5c0(&local_b0,param_3);
    local_38 = (undefined8 *)*puVar6;
    *puVar6 = 0;
    FUN_18001b1f0(param_1 + 0x78,&local_38);
    local_150 = local_b0;
    if (local_38 != (undefined8 *)0x0) {
      (**(code **)*local_38)(local_38,1);
      local_150 = local_b0;
    }
    goto LAB_180016394;
  case 0x62:
  case 0x68:
    puVar6 = (undefined8 *)FUN_18001d680(&local_60,param_3);
    local_38 = (undefined8 *)*puVar6;
    *puVar6 = 0;
    FUN_18001b1f0(param_1 + 0x78,&local_38);
    local_150 = local_60;
    if (local_38 != (undefined8 *)0x0) {
      (**(code **)*local_38)(local_38,1);
      local_150 = local_60;
    }
    goto LAB_180016394;
  case 99:
    puVar6 = (undefined8 *)FUN_18001d740(&local_a0,param_3);
    local_38 = (undefined8 *)*puVar6;
    *puVar6 = 0;
    FUN_18001b1f0(param_1 + 0x78,&local_38);
    if (local_38 != (undefined8 *)0x0) {
      (**(code **)*local_38)(local_38,1);
    }
    if (local_a0 != (void *)0x0) {
      operator_delete(local_a0);
    }
    break;
  case 100:
    puVar6 = (undefined8 *)FUN_18001d920(&local_e0,param_3);
    local_38 = (undefined8 *)*puVar6;
    *puVar6 = 0;
    FUN_18001b1f0(param_1 + 0x78,&local_38);
    if (local_38 != (undefined8 *)0x0) {
      (**(code **)*local_38)(local_38,1);
    }
    if (local_e0 != (void *)0x0) {
      operator_delete(local_e0);
    }
    break;
  case 0x65:
    puVar6 = (undefined8 *)FUN_18001db00(&local_148,param_3);
    local_38 = (undefined8 *)*puVar6;
    *puVar6 = 0;
    FUN_18001b1f0(param_1 + 0x78,&local_38);
    if (local_38 != (undefined8 *)0x0) {
      (**(code **)*local_38)(local_38,1);
    }
    if (local_148 != (void *)0x0) {
      operator_delete(local_148);
    }
    break;
  case 0x66:
    puVar6 = (undefined8 *)FUN_18001db60(&local_138,param_3);
    local_38 = (undefined8 *)*puVar6;
    *puVar6 = 0;
    FUN_18001b1f0(param_1 + 0x78,&local_38);
    if (local_38 != (undefined8 *)0x0) {
      (**(code **)*local_38)(local_38,1);
    }
    if (local_138 != (void *)0x0) {
      operator_delete(local_138);
    }
    break;
  case 0x6c:
    puVar6 = (undefined8 *)FUN_18001d440(&local_c8,param_3);
    local_38 = (undefined8 *)*puVar6;
    *puVar6 = 0;
    FUN_18001b1f0(param_1 + 0x78,&local_38);
    local_150 = local_c8;
    if (local_38 != (undefined8 *)0x0) {
      (**(code **)*local_38)(local_38,1);
      local_150 = local_c8;
    }
    goto LAB_180016394;
  case 0x6d:
    puVar6 = (undefined8 *)FUN_18001d8c0(&local_90,param_3);
    local_38 = (undefined8 *)*puVar6;
    *puVar6 = 0;
    FUN_18001b1f0(param_1 + 0x78,&local_38);
    if (local_38 != (undefined8 *)0x0) {
      (**(code **)*local_38)(local_38,1);
    }
    if (local_90 != (void *)0x0) {
      operator_delete(local_90);
    }
    break;
  case 0x6e:
    puVar6 = (undefined8 *)FUN_18001d3e0(&local_150,param_3);
    local_38 = (undefined8 *)*puVar6;
    *puVar6 = 0;
    FUN_18001b1f0(param_1 + 0x78,&local_38);
    if (local_38 != (undefined8 *)0x0) {
      (**(code **)*local_38)(local_38,1);
    }
LAB_180016394:
    if (local_150 != (undefined8 *)0x0) {
      (**(code **)*local_150)(local_150,1);
    }
    break;
  case 0x70:
    puVar6 = (undefined8 *)FUN_18001dc80(&local_108,param_3);
    local_38 = (undefined8 *)*puVar6;
    *puVar6 = 0;
    FUN_18001b1f0(param_1 + 0x78,&local_38);
    if (local_38 != (undefined8 *)0x0) {
      (**(code **)*local_38)(local_38,1);
    }
    if (local_108 != (void *)0x0) {
      operator_delete(local_108);
    }
    break;
  case 0x72:
    puVar6 = (undefined8 *)FUN_18001dce0(&local_f8,param_3);
    local_38 = (undefined8 *)*puVar6;
    *puVar6 = 0;
    FUN_18001b1f0(param_1 + 0x78,&local_38);
    if (local_38 != (undefined8 *)0x0) {
      (**(code **)*local_38)(local_38,1);
    }
    if (local_f8 != (void *)0x0) {
      operator_delete(local_f8);
    }
    break;
  case 0x73:
    puVar6 = (undefined8 *)FUN_18001dff0(&local_68,param_3);
    local_38 = (undefined8 *)*puVar6;
    *puVar6 = 0;
    FUN_18001b1f0(param_1 + 0x78,&local_38);
    if (local_38 != (undefined8 *)0x0) {
      (**(code **)*local_38)(local_38,1);
    }
    if (local_68 != (void *)0x0) {
      operator_delete(local_68);
    }
    break;
  case 0x74:
    puVar6 = (undefined8 *)FUN_18001d500(&local_80,param_3);
    local_38 = (undefined8 *)*puVar6;
    *puVar6 = 0;
    FUN_18001b1f0(param_1 + 0x78,&local_38);
    if (local_38 != (undefined8 *)0x0) {
      (**(code **)*local_38)(local_38,1);
    }
    if (local_80 != (void *)0x0) {
      operator_delete(local_80);
    }
    break;
  case 0x76:
    puVar6 = (undefined8 *)FUN_18001d560(&local_130,param_3);
    local_38 = (undefined8 *)*puVar6;
    *puVar6 = 0;
    FUN_18001b1f0(param_1 + 0x78,&local_38);
    if (local_38 != (undefined8 *)0x0) {
      (**(code **)*local_38)(local_38,1);
    }
    if (local_130 != (void *)0x0) {
      operator_delete(local_130);
    }
    break;
  case 0x7a:
    puVar6 = (undefined8 *)FUN_18001de00(&local_b8,param_3);
    local_38 = (undefined8 *)*puVar6;
    *puVar6 = 0;
    FUN_18001b1f0(param_1 + 0x78,&local_38);
    if (local_38 != (undefined8 *)0x0) {
      (**(code **)*local_38)(local_38,1);
    }
    if (local_b8 != (void *)0x0) {
      operator_delete(local_b8);
    }
  }
  return;
}

