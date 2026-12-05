// rea decompile_all
// name: FUN_18001a320
// address: 0x18001a320
// body: available
// range: 0x18001a320-0x18001a55e inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 * FUN_18001a320(undefined8 param_1,undefined4 param_2,undefined8 *param_3)

{
  char cVar1;
  longlong lVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined8 uVar5;
  undefined8 *puVar6;
  
  puVar6 = (undefined8 *)0x0;
  puVar3 = puVar6;
  switch(param_2) {
  case 0:
    lVar2 = FUN_18003ef84(0x210,&DAT_18005ec89);
    if (lVar2 != 0) {
      puVar3 = (undefined8 *)FUN_18000d290(lVar2);
    }
    break;
  case 1:
    lVar2 = FUN_18003ef84(0x238,&DAT_18005ec89);
    if (lVar2 != 0) {
      puVar3 = (undefined8 *)FUN_1800346f0(lVar2);
    }
    break;
  case 2:
    lVar2 = FUN_18003ef84(0x280,&DAT_18005ec89);
    if (lVar2 != 0) {
      puVar3 = (undefined8 *)FUN_180034df0(lVar2);
    }
    break;
  case 3:
    puVar4 = (undefined8 *)FUN_18003ef84(0x200,&DAT_18005ec89);
    if (puVar4 != (undefined8 *)0x0) {
      FUN_180003070(puVar4);
      *puVar4 = CMQCommSubject::vftable;
      FUN_1800383d0(puVar4 + 0x39);
      puVar4[0x3e] = 0;
      puVar4[0x3f] = 0;
      uVar5 = FUN_1800100a0();
      puVar4[0x3e] = uVar5;
      *(undefined4 *)((longlong)puVar4 + 0x7c) = 3;
      puVar3 = puVar4;
    }
    break;
  case 4:
    lVar2 = FUN_18003ef84(0x240,&DAT_18005ec89);
    if (lVar2 != 0) {
      puVar3 = (undefined8 *)FUN_180036bb0(lVar2);
    }
    break;
  case 5:
    puVar4 = (undefined8 *)FUN_18003ef84(0x230,&DAT_18005ec89);
    if (puVar4 != (undefined8 *)0x0) {
      FUN_180003070(puVar4);
      *puVar4 = CMQCommRequire::vftable;
      FUN_1800383d0(puVar4 + 0x3a);
      puVar4[0x3f] = 0;
      puVar4[0x40] = 0;
      FUN_1800383d0(puVar4 + 0x41);
      LOCK();
      *(undefined4 *)(puVar4 + 0x39) = 0;
      UNLOCK();
      *(undefined4 *)((longlong)puVar4 + 0x7c) = 5;
      puVar3 = puVar4;
    }
    break;
  case 6:
    goto switchD_18001a366_caseD_6;
  default:
    cVar1 = FUN_180002bf0(4);
    if (cVar1 != '\0') {
      uVar5 = FUN_180002910();
      FUN_180002af0(uVar5,4,"[%s@%d] not support worker mode[%d]","CCommFactory::CreateMQWorker",
                    0xc3,param_2);
    }
    puVar6 = (undefined8 *)0x1;
    goto LAB_18001a547;
  }
  if (puVar3 == (undefined8 *)0x0) {
switchD_18001a366_caseD_6:
    puVar6 = (undefined8 *)0x3;
  }
LAB_18001a547:
  *param_3 = puVar3;
  return puVar6;
}

