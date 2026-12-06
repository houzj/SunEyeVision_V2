// rea decompile_all
// name: FUN_180022f80
// address: 0x180022f80
// body: available
// range: 0x180022f80-0x180023184 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


ushort * FUN_180022f80(undefined4 param_1,ushort *param_2,longlong *param_3)

{
  ushort uVar1;
  undefined8 *puVar2;
  longlong lVar3;
  ushort *in_RCX;
  ushort *puVar4;
  uint uVar5;
  undefined4 uVar6;
  undefined4 local_68;
  undefined4 uStack_64;
  undefined4 uStack_60;
  undefined4 uStack_5c;
  undefined8 local_58;
  undefined8 local_48;
  undefined8 uStack_40;
  undefined8 local_38;
  undefined8 local_28;
  undefined8 uStack_20;
  
  uVar1 = *in_RCX;
  if ((uVar1 == 0x7d) || (uVar1 == 0x3a)) {
    FUN_18000ab00(*param_3,0);
    return in_RCX;
  }
  if ((ushort)(uVar1 - 0x30) < 10) {
    if (uVar1 == 0x30) {
      puVar4 = in_RCX + 1;
      uVar5 = 0;
    }
    else {
      uVar5 = 0;
      puVar4 = in_RCX;
      do {
        if (0xccccccc < uVar5) {
          uVar5 = 0x80000000;
          goto LAB_18002300e;
        }
        puVar4 = puVar4 + 1;
        uVar5 = (uint)uVar1 + (uVar5 * 5 + -0x18) * 2;
      } while ((puVar4 != param_2) && (uVar1 = *puVar4, (ushort)(uVar1 - 0x30) < 10));
      if (0x7fffffff < uVar5) {
LAB_18002300e:
        param_1 = FUN_1800023b0(in_RCX,"number is too big");
      }
    }
    in_RCX = puVar4;
    if ((puVar4 != param_2) && ((*puVar4 == 0x7d || (*puVar4 == 0x3a)))) {
      FUN_18000ac40(*param_3,uVar5);
      return puVar4;
    }
  }
  else if (((ushort)(uVar1 - 0x41) < 0x3a) &&
          (puVar4 = in_RCX,
          (0x3ffffff43ffffffU >> ((ulonglong)(ushort)(uVar1 - 0x41) & 0x3f) & 1) != 0)) {
    while (puVar4 = puVar4 + 1, puVar4 != param_2) {
      uVar1 = *puVar4;
      if (((0x39 < (ushort)(uVar1 - 0x41)) ||
          ((0x3ffffff43ffffffU >> ((ulonglong)(ushort)(uVar1 - 0x41) & 0x3f) & 1) == 0)) &&
         ((uVar1 < 0x30 || (0x39 < uVar1)))) break;
    }
    puVar2 = (undefined8 *)*param_3;
    uStack_20 = (longlong)puVar4 - (longlong)in_RCX >> 1;
    lVar3 = puVar2[1];
    local_68 = *(undefined4 *)(lVar3 + 0x20);
    uStack_64 = *(undefined4 *)(lVar3 + 0x24);
    uStack_60 = *(undefined4 *)(lVar3 + 0x28);
    uStack_5c = *(undefined4 *)(lVar3 + 0x2c);
    local_28 = in_RCX;
    FUN_1800093b0(lVar3 + 0x38,&local_68);
    local_68 = (undefined4)local_28;
    uStack_64 = local_28._4_4_;
    uStack_60 = (undefined4)uStack_20;
    uStack_5c = uStack_20._4_4_;
    local_48 = 0;
    uStack_40 = 0;
    local_38 = 0;
    uVar6 = FUN_1800228b0(lVar3 + 0x38,&local_48,&local_68);
    if ((int)local_38 == 0) {
      FUN_1800023b0(uVar6,"argument not found");
    }
    local_68 = (undefined4)local_48;
    uStack_64 = local_48._4_4_;
    uStack_60 = (undefined4)uStack_40;
    uStack_5c = uStack_40._4_4_;
    local_58 = local_38;
    FUN_18000b720(*puVar2,&local_68);
    return puVar4;
  }
  FUN_1800023b0(param_1,"invalid format string");
  return in_RCX;
}

